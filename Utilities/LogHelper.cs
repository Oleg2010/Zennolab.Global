// Decompiled with JetBrains decompiler
// Type: Global.Utilities.LogHelper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using NLog;
using System;
using System.IO;
using System.Windows.Forms;

#nullable disable
namespace Global.Utilities;

public static class LogHelper
{
  private static Logger _log = LogManager.GetCurrentClassLogger();
  private static string _mainGroup = "ZennoPoster";
  private static string _subGroup = "Log";
  private static string _name = "DetailedLogEnabled";

  public static bool ReadAndUpdateNLogConfig(bool throwException = false)
  {
    bool enable = false;
    try
    {
      enable = GlobalSettings.Settings.ReadSetting<bool>(LogHelper._mainGroup, LogHelper._subGroup, LogHelper._name, (object) false);
      LogHelper.SetNlog(enable, throwException);
    }
    catch (Exception ex)
    {
      LogHelper._log.Debug(ex, "log helper error when reading nlog config from global settings");
      if (throwException)
        throw;
    }
    return enable;
  }

  public static void SetDetailedLogTo(bool enable, bool throwException = false)
  {
    try
    {
      GlobalSettings.Settings.WriteSetting(LogHelper._mainGroup, LogHelper._subGroup, LogHelper._name, (object) enable);
      LogHelper.SetNlog(enable, throwException);
    }
    catch (Exception ex)
    {
      LogHelper._log.Debug(ex, "log helper error when writing nlog config into global settings");
      if (!throwException)
        return;
      throw;
    }
  }

  private static void SetNlog(bool enable, bool throwException)
  {
    try
    {
      string str1 = $"{Application.StartupPath}\\NLog.config";
      string str2 = File.Exists(str1) ? File.ReadAllText(str1) : throw new FileNotFoundException("nlog config file not found", str1);
      string contents1 = enable ? str2.Replace("minlevel=\"Debug\"", "minlevel=\"Trace\"") : str2.Replace("minlevel=\"Trace\"", "minlevel=\"Debug\"");
      if (str2 != contents1)
        File.WriteAllText(str1, contents1);
      string str3 = $"{Application.StartupPath}\\ServiceProcesses\\NLog.config";
      string str4 = File.Exists(str3) ? File.ReadAllText(str3) : throw new FileNotFoundException("nlog config file not found", str3);
      string contents2 = enable ? str4.Replace("minlevel=\"Debug\"", "minlevel=\"Trace\"") : str4.Replace("minlevel=\"Trace\"", "minlevel=\"Debug\"");
      if (!(str4 != contents2))
        return;
      File.WriteAllText(str3, contents2);
    }
    catch (Exception ex)
    {
      LogHelper._log.Debug(ex, "log helper error when setting nlog config");
      if (!throwException)
        return;
      throw;
    }
  }
}
