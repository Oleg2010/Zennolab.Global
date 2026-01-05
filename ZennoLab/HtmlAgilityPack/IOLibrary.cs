// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.HtmlAgilityPack.IOLibrary
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.IO;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.Zennolab.HtmlAgilityPack;

[StructLayout(LayoutKind.Sequential, Size = 1)]
internal struct IOLibrary
{
  internal static void CopyAlways(string source, string target)
  {
    if (!File.Exists(source))
      return;
    Directory.CreateDirectory(Path.GetDirectoryName(target));
    IOLibrary.MakeWritable(target);
    File.Copy(source, target, true);
  }

  internal static void MakeWritable(string path)
  {
    if (!File.Exists(path))
      return;
    File.SetAttributes(path, File.GetAttributes(path) & ~FileAttributes.ReadOnly);
  }
}
