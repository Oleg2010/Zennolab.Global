// Decompiled with JetBrains decompiler
// Type: Global.Helpers.FileInfoExtensions
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.NtfsHelpers.IO;
using System;
using System.IO;

#nullable disable
namespace Global.Helpers;

public static class FileInfoExtensions
{
  private const string ZONEIDENTIFIERSTREAMNAME = "Zone.Identifier";

  public static void Unblock(this FileInfo file)
  {
    if (file == null)
      throw new ArgumentNullException(nameof (file));
    if (!file.Exists)
      throw new FileNotFoundException("Unable to find the specified file.", file.FullName);
    if (!file.Exists || !file.AlternateDataStreamExists("Zone.Identifier"))
      return;
    file.DeleteAlternateDataStream("Zone.Identifier");
  }

  public static bool TryUnblock(this FileInfo file)
  {
    try
    {
      file.Unblock();
    }
    catch
    {
      return false;
    }
    return true;
  }
}
