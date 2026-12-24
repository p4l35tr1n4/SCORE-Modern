using System;using System.IO;using System.Collections.Generic;
namespace ScoreModern {
 internal struct PrintedFontSelection {public string Name;public float EmX,EmY;public bool Outline;}
 internal static class PrintedFontCarry {
  [ThreadStatic]static PrintedFontSelection current;
  internal static PrintedFontSelection Checkpoint {get{return current;}set{current=value;}}
  internal static void Begin(){current=new PrintedFontSelection();}
  internal static PrintedFontSelection Select(string name,float x,float y,bool outline=false){if(name!=null)current=new PrintedFontSelection{Name=name,EmX=x,EmY=y,Outline=outline};if(current.Name==null)throw new NotSupportedException("Missing SCORE font before a verified printed font selection.");return current;}
 }
 public sealed partial class ScoreText {
  void RefreshOriginalMetricFace(int face){
   if(face>=0&&face<90&&!originalAlignmentMetricFaces.Contains(face)){
    string path=NativeLibraryLocation.FileFor(RootDirectory,"FM"+face.ToString("00")+".PSC");
    if(File.Exists(path)){
     var records=FortranRecords.Read(File.ReadAllBytes(path));byte[] b=records[0];
     if(b.Length>=354){var refreshed=new Face{Name=System.Text.Encoding.ASCII.GetString(b,0,28).Trim(),Widths=new short[163]};for(int n=0;n<163;n++)refreshed.Widths[n]=BitConverter.ToInt16(b,28+n*2);if(records.Count>1&&records[1].Length==326){refreshed.RightEdges=new short[163];for(int n=0;n<163;n++)refreshed.RightEdges[n]=BitConverter.ToInt16(records[1],n*2);}faces[face]=refreshed;RecordOriginalMetricFace(face);}else faces.Remove(face);
    }else faces.Remove(face);
   }
  }
  void RequireMetricFace(int face){if(face<0||face>=90||!faces.ContainsKey(face))throw new InvalidDataException("SCORE font "+face+" has no readable FM"+face.ToString("00")+".PSC in the active LIB. Supply its original metrics; no replacement font or metrics have been selected.");}
  bool MissingPrintedFace(int face){RequireMetricFace(face);return false;}
  int PrintedMetricFace(int face){if(face>=90)return face;RequireMetricFace(face);return face;}
 }
}
