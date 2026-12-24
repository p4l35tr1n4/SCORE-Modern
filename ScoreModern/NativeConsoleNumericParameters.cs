using System;using System.Globalization;using System.IO;using System.Linq;using ScoreModern.RecoveredFragments;
namespace ScoreModern {public sealed partial class Editor {
 // SCORE 3.11 resident16D3:05EF..0799 stores a binary32 mantissa before
 // division. The numeric caller at16D3:0552 consumes only a completed
 // reader result. On a failed read it rescans the suffix as more controls;
 // fresh D01 witnesses show that this can clear an unrelated P8.
 float[] ConsoleNumericParameters(string[] fields){
  var values=fields.Select(f=>Single.Parse(f,CultureInfo.InvariantCulture)).ToArray();
  // This adapter is verified for one item-edit parameter/value pair.
  // GUI fields, multi-pair commands, F2 and SCOR4 keep their own readers.
  if(scor4Interface||mode!=ScreenMode.Edit||canvas.Selected==null||fields.Length!=2)return values;
  int consumed=0;string token=fields[1];
  float value=InputRealReader.Read(token,ref consumed);
  if(token.StartsWith("+",StringComparison.Ordinal)||consumed!=token.Length)
   throw new NotSupportedException("This value crosses SCORE's console numeric-reader boundary. Use a shorter decimal, or enter the value in the parameter grid. The score has not been changed.");
  values[1]=value;return values;
 }
}}
