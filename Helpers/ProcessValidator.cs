// Decompiled with JetBrains decompiler
// Type: Global.Helpers.ProcessValidator
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using NLog;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

#nullable disable
namespace Global.Helpers;

public static class ProcessValidator
{
  private static readonly List<string> _criticalProcess = new List<string>()
  {
    "smss",
    "csrss",
    "wininit",
    "logonui",
    "lsass",
    "services",
    "svchost",
    "explorer",
    "winlogon",
    "dwm"
  };
  private static Logger _log = LogManager.GetCurrentClassLogger();

  public static bool KillProcessById(int id, int timeout = 5000)
  {
    try
    {
      Process processById = Process.GetProcessById(id);
      string name = processById.ProcessName;
      if (ProcessValidator._criticalProcess.Any<string>((Func<string, bool>) (vipName => name.ToLower().Contains(vipName))))
        return false;
      if (!processById.HasExited)
      {
        processById.Kill();
        processById.WaitForExit(timeout);
      }
      return true;
    }
    catch (Exception ex)
    {
      ProcessValidator._log.Debug(ex, " exception when killing a process with id = " + id.ToString());
    }
    return false;
  }

  public static bool IsVIP(int id)
  {
    try
    {
      string name = Process.GetProcessById(id).ProcessName;
      return ProcessValidator._criticalProcess.Any<string>((Func<string, bool>) (vipName => name.ToLower().Contains(vipName)));
    }
    catch (Exception ex)
    {
      ProcessValidator._log.Debug(ex, " exception when killing a process with id = " + id.ToString());
    }
    return true;
  }

  public static bool IsVIP(Process process)
  {
    return process != null && ProcessValidator.IsVIP(process.Id);
  }
}
