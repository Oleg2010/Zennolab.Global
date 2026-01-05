// Decompiled with JetBrains decompiler
// Type: Global.GlobalSettings
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.Properties;
using Global.SettingsManager;
using Global.SettingsManager.Enums;
using NLog;
using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using ZennoLab.LogLibrary;

#nullable disable
namespace Global;

public static class GlobalSettings
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  private static SettingsDataStructure _sds;

  public static void Init(string fileName, bool @readonly = true)
  {
    if (!File.Exists(fileName) && !File.Exists(fileName + ".json"))
    {
      StackTrace stackTrace = new StackTrace();
      GlobalSettings._log.Fatal<string, StackTrace>("Global Settings: no such file \"{0}\". Stack: {1}", fileName, stackTrace);
    }
    GlobalSettings._sds = new SettingsDataStructure(fileName, true, true, @readonly);
    GlobalSettings.InitInternal();
    GlobalSettings.InitLog();
    GlobalSettings.InitInstanceFlags();
  }

  public static void Init(bool @readonly = true)
  {
    GlobalSettings.Init(SettingsLocationManager.Instance.GetFilePath(SettingsType.Settings, Constants.settingglobalfile), @readonly);
  }

  private static void InitLog()
  {
    int maxTime = GlobalSettings.Settings.ReadSetting<int>("ZennoPoster", "Log", "MaxLiveTime", (object) 2);
    int num1 = GlobalSettings.Settings.ReadSetting<int>("ZennoPoster", "Log", "MaxCountForGuid", (object) 300);
    int defaultValue = GlobalSettings.Settings.ReadSetting<int>("ZennoPoster", "Log", "MessageSize", (object) 10);
    bool flag = GlobalSettings.Settings.ReadSetting<bool>("ZennoPoster", "Log", "UseFileMessageSize", (object) false);
    int num2 = GlobalSettings.Settings.ReadSetting<int>("ZennoPoster", "Log", "FileMessageSize", (object) defaultValue);
    int maxCount = num1;
    int messageSize = defaultValue;
    int num3 = flag ? 1 : 0;
    int fileMessageSize = num2;
    InternalError.Init(maxTime, maxCount, messageSize, num3 != 0, fileMessageSize);
  }

  private static void InitInstanceFlags()
  {
    Variables.UseDoEvents = GlobalSettings.Settings.ReadSetting<bool>("ZennoPoster", "Instance", "UseDoEvents", (object) true);
    Variables.UseRaiseIdle = GlobalSettings.Settings.ReadSetting<bool>("ZennoPoster", "Instance", "UseRaiseIdle", (object) false);
  }

  private static void InitInternal()
  {
    try
    {
      Assembly assembly = Assembly.GetEntryAssembly();
      if ((object) assembly == null)
        assembly = Assembly.GetExecutingAssembly();
      string path1 = Path.GetDirectoryName(new Uri(assembly.CodeBase).LocalPath) + "\\Logs";
      if (!Directory.Exists(path1))
        Directory.CreateDirectory(path1);
      string path2 = path1 + "\\GS";
      if (!Directory.Exists(path2))
        Directory.CreateDirectory(path2);
      string path3 = path2 + "\\PM";
      if (!Directory.Exists(path3))
        Directory.CreateDirectory(path3);
      string path4 = path2 + "\\ZP";
      if (!Directory.Exists(path4))
        Directory.CreateDirectory(path4);
      if (Directory.Exists(GlobalSettings.TrashFolder))
        return;
      Directory.CreateDirectory(GlobalSettings.TrashFolder);
    }
    catch (Exception ex)
    {
      GlobalSettings._log.Debug(ex, "Creating trash folders for settings");
    }
  }

  public static string TrashFolder
  {
    get
    {
      string defaultValue = "\\Trash";
      if (GlobalSettings._sds == null)
        GlobalSettings.Init();
      string trashFolder = GlobalSettings.Settings.ReadSetting<string>("Instance", "Main", "CacheCookiePath", (object) defaultValue);
      if (trashFolder.StartsWith("\\"))
      {
        Assembly assembly = Assembly.GetEntryAssembly();
        if ((object) assembly == null)
          assembly = Assembly.GetExecutingAssembly();
        trashFolder = Path.GetDirectoryName(new Uri(assembly.CodeBase).LocalPath) + trashFolder;
      }
      return trashFolder;
    }
  }

  public static int InstanceCommandTimeout
  {
    get
    {
      int defaultValue = 5;
      if (GlobalSettings._sds == null)
        GlobalSettings.Init();
      return GlobalSettings.Settings.ReadSetting<int>("Instance", "Main", nameof (InstanceCommandTimeout), (object) defaultValue);
    }
    set
    {
      GlobalSettings.Settings.WriteSetting("Instance", "Main", nameof (InstanceCommandTimeout), (object) value);
    }
  }

  public static SettingsDataStructure Settings
  {
    get
    {
      if (GlobalSettings._sds == null)
      {
        StackTrace stackTrace = new StackTrace();
        GlobalSettings._log.Debug(ZennoLab_GlobalStringResources.обращение_к_неинициализированному + stackTrace?.ToString());
        try
        {
          GlobalSettings.Init();
        }
        catch (Exception ex)
        {
          GlobalSettings._log.Fatal(ex, "Global Settings not initialized");
          LogManager.Flush();
          Process.GetCurrentProcess().Kill();
        }
      }
      return GlobalSettings._sds;
    }
  }
}
