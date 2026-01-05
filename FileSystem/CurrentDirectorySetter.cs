// Decompiled with JetBrains decompiler
// Type: Global.FileSystem.CurrentDirectorySetter
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using NLog;
using System;
using System.IO;
using System.Reflection;

#nullable disable
namespace Global.FileSystem;

public static class CurrentDirectorySetter
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();

  public static void SetProperCurrentDirectory()
  {
    try
    {
      Environment.CurrentDirectory = Path.GetDirectoryName(new Uri(Assembly.GetExecutingAssembly().CodeBase).LocalPath);
    }
    catch (Exception ex)
    {
      CurrentDirectorySetter._log.Fatal(ex, "failed to set working directory");
    }
  }
}
