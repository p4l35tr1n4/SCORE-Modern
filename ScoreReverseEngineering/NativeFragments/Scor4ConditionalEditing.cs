using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace ScoreModern.RecoveredFragments {
 // SCOR4 manual additions, printed page 7: the built-in IF command, not the
 // separate Conditional Editor MAC/STP language. Arrays contain P1 at index 0.
 // File backup, Undo and clipboard persistence belong to the calling host.
 public sealed class Scor4ConditionalResult {
  public readonly float[][] Records;
  public readonly int[] SourceIndices,MatchedIndices,ChangedIndices,DeletedIndices,CutIndices;
  internal Scor4ConditionalResult(List<float[]> rows,List<int> source,List<int> matched,List<int> changed,List<int> deleted,List<int> cut){Records=rows.ToArray();SourceIndices=source.ToArray();MatchedIndices=matched.ToArray();ChangedIndices=changed.ToArray();DeletedIndices=deleted.ToArray();CutIndices=cut.ToArray();}
 }
 public sealed class Scor4ConditionalProgram {
  sealed class Expression {
   internal readonly Func<float[],double> Evaluate;internal readonly bool Boolean;
   internal Expression(Func<float[],double> evaluate,bool boolean=false){Evaluate=evaluate;Boolean=boolean;}
  }
  sealed class Assignment {internal int Parameter;internal Expression Value;}
  readonly Expression condition;readonly Assignment[] assignments;readonly bool delete,cut;
  readonly int[] written;
  public int[] AssignedParameters {get{return (int[])written.Clone();}}
  public bool Deletes {get{return delete;}}public bool Cuts {get{return cut;}}
  Scor4ConditionalProgram(Expression test,List<Assignment> changes,bool del,bool copy){condition=test;assignments=changes.ToArray();delete=del;cut=copy;written=changes.ConvertAll(a=>a.Parameter).ToArray();}
  public static Scor4ConditionalProgram Compile(string statement){return new Parser(statement).Compile();}
  static double Finite(double value){if(Double.IsNaN(value)||Double.IsInfinity(value))throw new InvalidDataException("A conditional expression produced a non-finite value.");return value;}
  static double Arithmetic(double value){Finite(value);if(Math.Abs(value)>Single.MaxValue)throw new InvalidDataException("A conditional expression exceeds the SCORE numeric range.");return (float)value;}
  static int ModInteger(double value){value=Math.Truncate(Finite(value));if(value<Int32.MinValue||value>Int32.MaxValue)throw new InvalidDataException("MOD operand exceeds the integer range.");return (int)value;}
  static double Read(float[] row,int parameter){return Finite(parameter<=row.Length?row[parameter-1]:0);}
  static bool Same(float a,float b){return BitConverter.ToInt32(BitConverter.GetBytes(a),0)==BitConverter.ToInt32(BitConverter.GetBytes(b),0);}
  public Scor4ConditionalResult Apply(IList<float[]> source){return Apply(source,null);}
  public Scor4ConditionalResult Apply(IList<float[]> source,Func<bool> cancelled){
   if(source==null)throw new ArgumentNullException("source");
   var rows=new List<float[]>();var indices=new List<int>();var matched=new List<int>();var changed=new List<int>();var deleted=new List<int>();var copied=new List<int>();
   for(int n=0;n<source.Count;n++){
    if(cancelled!=null&&cancelled())throw new OperationCanceledException();if(source[n]==null)throw new ArgumentException("Conditional source records cannot be null.","source");
    var before=source[n];var row=(float[])before.Clone();
    try{
     if(condition.Evaluate(row)!=0){
      matched.Add(n);if(delete){deleted.Add(n);continue;}if(cut)copied.Add(n);
      foreach(var assignment in assignments){double value=Finite(assignment.Value.Evaluate(row));if(Math.Abs(value)>Single.MaxValue)throw new InvalidDataException("A conditional assignment exceeds the SCORE numeric range.");if(row.Length<assignment.Parameter)Array.Resize(ref row,assignment.Parameter);row[assignment.Parameter-1]=(float)value;}
      bool difference=row.Length!=before.Length;for(int p=0;!difference&&p<row.Length;p++)difference=!Same(row[p],before[p]);if(difference)changed.Add(n);
     }
    }catch(Exception e){if(e is OperationCanceledException)throw;throw new InvalidDataException("Conditional editing, item "+(n+1)+": "+e.Message,e);}
    rows.Add(row);indices.Add(n);
   }
   return new Scor4ConditionalResult(rows,indices,matched,changed,deleted,copied);
  }
  sealed class Parser {
   readonly string text;int at,start,groupDepth;string token;double number;bool numeric;int parameter;
   internal Parser(string value){text=value??"";Next();}
   InvalidDataException Error(string message){return new InvalidDataException(message+" at character "+(start+1)+" in the SCOR4 IF statement.");}
   void Next(){
    while(at<text.Length&&Char.IsWhiteSpace(text[at]))at++;start=at;numeric=false;parameter=0;if(at==text.Length){token=null;return;}char c=text[at++];
    if(c>='0'&&c<='9'||c=='.'){
     while(at<text.Length&&(text[at]>='0'&&text[at]<='9'||text[at]=='.'))at++;
     token=text.Substring(start,at-start);int dot=token.IndexOf('.'),whole=dot<0?token.Length:dot,fraction=dot<0?0:token.Length-dot-1;
     if(whole>4||fraction>3||!Double.TryParse(token,NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out number))throw Error("Use a number with at most four integer and three decimal digits");numeric=true;return;
    }
    if(Char.IsLetter(c)){
     while(at<text.Length&&Char.IsLetterOrDigit(text[at]))at++;token=text.Substring(start,at-start).ToUpperInvariant();
     if(token.Length>1&&token[0]=='P'&&Int32.TryParse(token.Substring(1),out parameter)){if(parameter<1||parameter>20)throw Error("Parameter numbers must be P1 through P20");}return;
    }
    token=c.ToString();if(at<text.Length&&(token+text[at]=="<>"||token+text[at]=="<="||token+text[at]==">="))token+=text[at++];
   }
   bool Take(string expected){if(token!=expected)return false;Next();return true;}
   void Need(string expected){if(!Take(expected))throw Error("Expected "+expected);}
   internal Scor4ConditionalProgram Compile(){
    Need("IF");Expression test=Or();if(!test.Boolean)throw Error("IF requires a comparison");Need("THEN");var changes=new List<Assignment>();bool del=false,copy=false;
    if(Take("DEL"))del=true;else if(Take("CUT"))copy=true;
    else{do{if(parameter==0)throw Error("Expected an assignment to Pn");int p=parameter;Next();Need("=");var value=Add();if(value.Boolean)throw Error("An assignment requires a numeric value");changes.Add(new Assignment{Parameter=p,Value=value});}while(Take(","));}
    if(token!=null)throw Error("Unexpected token "+token);return new Scor4ConditionalProgram(test,changes,del,copy);
   }
   // Original SCOR4 evaluates both logic and arithmetic in written order.
   // AND does not bind more tightly than OR, nor * more tightly than +.
   Expression Or(){var left=Compare();while(token=="AND"||token=="OR"){string op=token;Next();var a=left;var b=Compare();if(!a.Boolean||!b.Boolean)throw Error(op+" requires comparisons");left=new Expression(r=>op=="AND"?(a.Evaluate(r)!=0&&b.Evaluate(r)!=0?1:0):(a.Evaluate(r)!=0||b.Evaluate(r)!=0?1:0),true);}return left;}
   Expression Compare(){
    var left=Add();string op=token;if(op!="="&&op!="<>"&&op!="~"&&op!="<"&&op!=">"&&op!="<="&&op!=">="&&op!="{"&&op!="}")return left;
    Next();var right=Add();if(left.Boolean||right.Boolean)throw Error("Compare numeric values");return new Expression(r=>{double x=Finite(left.Evaluate(r)),y=Finite(right.Evaluate(r));bool yes=op=="="?x==y:op=="<>"||op=="~"?x!=y:op=="<"?x<y:op==">"?x>y:op=="<="||op=="{"?x<=y:x>=y;return yes?1:0;},true);
   }
   Expression Add(){var left=Unary();while(token=="+"||token=="-"||token=="*"||token=="/"){string op=token;Next();var a=left;var b=Unary();if(a.Boolean||b.Boolean)throw Error("Arithmetic requires numeric values");left=new Expression(r=>Arithmetic(op=="+"?a.Evaluate(r)+b.Evaluate(r):op=="-"?a.Evaluate(r)-b.Evaluate(r):op=="*"?a.Evaluate(r)*b.Evaluate(r):a.Evaluate(r)/b.Evaluate(r)));}return left;}
   Expression Unary(){if(token=="+"||token=="-"){bool negative=token=="-";Next();if(!numeric)throw Error("A sign must precede a number; use 0-Pn to negate a parameter");double value=(float)number*(negative?-1:1);Next();return new Expression(r=>value);}return Primary();}
   Expression Primary(){
    if(parameter!=0){int p=parameter;Next();return new Expression(r=>Read(r,p));}
    if(numeric){double value=(float)number;Next();return new Expression(r=>value);}
    if(Take("MOD")){Need("(");if(parameter==0)throw Error("MOD requires a parameter as its first argument");var left=Primary();Need(",");var right=Add();if(right.Boolean)throw Error("MOD requires a numeric divisor");Need(")");return new Expression(r=>{int x=ModInteger(left.Evaluate(r)),y=ModInteger(right.Evaluate(r));if(y==0)throw new InvalidDataException("MOD divisor must not truncate to zero.");return Arithmetic((long)x%y);});}
    if(Take("(")){if(++groupDepth>1)throw Error("SCOR4 does not support nested grouping parentheses");var expression=Or();Need(")");groupDepth--;return expression;}
    throw Error("Expected a parameter, number, MOD or parenthesized expression");
   }
  }
 }
}
