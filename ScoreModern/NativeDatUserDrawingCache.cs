using System;using System.IO;using System.Collections.Generic;using System.Runtime.CompilerServices;
namespace ScoreModern {
 // SCORE DAT keeps named banks in insertion order. Hits do not promote them.
 // Original 0E38:0B5D..0E86: limits in the resident header are 18 banks,
 // 180 directory entries (including its end pointer), and 12000 words.
 internal static class NativeDatUserDrawingCache {
  sealed class Entry {internal string Key;internal Glyph[] Glyphs;internal int Words,Count;}
  sealed class Bank {internal readonly List<Entry> Entries=new List<Entry>();internal int Revision=-1;}
  static readonly ConditionalWeakTable<DrawingLibrary,Bank> Banks=new ConditionalWeakTable<DrawingLibrary,Bank>();
  internal static Glyph[] Get(DrawingLibrary owner,string path,string name){
   var bank=Banks.GetOrCreateValue(owner);lock(bank){
    int revision=NativeLibraryLocation.RevisionFor(owner.Root);
    if(bank.Revision!=revision){bank.Entries.Clear();bank.Revision=revision;}
    string key=name.ToUpperInvariant();key=key.Substring(0,Math.Min(5,key.Length));
    foreach(var entry in bank.Entries)if(String.Equals(entry.Key,key,StringComparison.Ordinal))return entry.Glyphs;
    var loaded=DrawingLibrary.Load(path);var records=FortranRecords.Read(File.ReadAllBytes(path),true);int count=10;
    for(int n=1;n<10;n++)if(BitConverter.ToInt16(records[0],n*2)<=BitConverter.ToInt16(records[0],(n-1)*2)){count=n;break;}
    var added=new Entry{Key=key,Glyphs=loaded,Words=records[1].Length/2,Count=count};
    if(added.Words>12000||added.Count+1>180)throw new NotSupportedException("DAT drawing exceeds the original named-library bank capacity.");
    bank.Entries.Add(added);
    for(;;){int words=0,glyphs=1;foreach(var e in bank.Entries){words+=e.Words;glyphs+=e.Count;}if(bank.Entries.Count<=18&&glyphs<=180&&words<=12000)break;bank.Entries.RemoveAt(0);}
    return loaded;
   }
  }
 }
}
