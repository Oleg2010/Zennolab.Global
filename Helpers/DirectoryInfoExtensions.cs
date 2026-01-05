// Decompiled with JetBrains decompiler
// Type: Global.Helpers.DirectoryInfoExtensions
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.NtfsHelpers.IO;
using System;
using System.Globalization;
using System.IO;

#nullable disable
namespace Global.Helpers;

public static class DirectoryInfoExtensions
{
  private const string ZONEIDENTIFIERSTREAMNAME = "Zone.Identifier";

  public static void Unblock(this DirectoryInfo directory) => directory.Unblock(false);

  public static void Unblock(this DirectoryInfo directory, bool isRecursive)
  {
    if (directory == null)
      throw new ArgumentNullException("file");
    if (!directory.Exists)
      throw new DirectoryNotFoundException(string.Format((IFormatProvider) CultureInfo.InvariantCulture, "The specified directory '{0}' cannot be found.", (object) directory.FullName));
    if (directory.AlternateDataStreamExists("Zone.Identifier"))
      directory.DeleteAlternateDataStream("Zone.Identifier");
    if (!isRecursive)
      return;
    foreach (DirectoryInfo directory1 in directory.GetDirectories())
      directory1.Unblock(true);
    foreach (FileInfo file in directory.GetFiles())
      file.Unblock();
  }
}
