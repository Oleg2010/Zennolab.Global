// Decompiled with JetBrains decompiler
// Type: Global.Browser.CmdParser
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Global.Browser;

public static class CmdParser
{
  public static int GetSwitchIndex(string[] args, string switchName)
  {
    switchName = CmdParser.AddDashesIfRequired(switchName);
    for (int switchIndex = 0; switchIndex < args.Length; ++switchIndex)
    {
      if (args[switchIndex].StartsWith(switchName))
        return switchIndex;
    }
    return -1;
  }

  public static bool HasSwitch(IEnumerable<string> args, string switchName)
  {
    if (!switchName.StartsWith("--"))
      switchName = "--" + switchName;
    return args.Any<string>((Func<string, bool>) (x => x.StartsWith(switchName)));
  }

  public static T GetSwitchValue<T>(IEnumerable<string> args, string switchName, T defaultValue = null)
  {
    return (T) Convert.ChangeType((object) CmdParser.GetSwitchValue(args, switchName, $"{defaultValue}"), typeof (T));
  }

  public static T GetSwitchValue<T>(string arg, string switchName, T defaultValue = null)
  {
    return (T) Convert.ChangeType((object) CmdParser.GetSwitchValue(arg, switchName, $"{defaultValue}"), typeof (T));
  }

  public static string GetSwitchValue(
    IEnumerable<string> args,
    string switchName,
    string defaultValue = null)
  {
    switchName = CmdParser.AddDashesIfRequired(switchName);
    switchName = CmdParser.AddEqualsIfRequired(switchName);
    return CmdParser.GetSwitchValue(args.FirstOrDefault<string>((Func<string, bool>) (x => x.StartsWith(switchName))), switchName, defaultValue);
  }

  public static string GetSwitchValue(
    string switchAndValue,
    string switchName,
    string defaultValue = null)
  {
    if (string.IsNullOrEmpty(switchAndValue))
      return defaultValue;
    switchName = CmdParser.AddDashesIfRequired(switchName);
    switchName = CmdParser.AddEqualsIfRequired(switchName);
    if (!switchAndValue.StartsWith(switchName))
      return defaultValue;
    string str = switchAndValue.Substring(switchName.Length);
    return string.IsNullOrEmpty(str) ? defaultValue : str;
  }

  private static string AddEqualsIfRequired(string switchName)
  {
    if (!switchName.EndsWith("="))
      switchName += "=";
    return switchName;
  }

  public static T GetEnumSwitchValue<T>(
    IEnumerable<string> args,
    string switchName,
    T defaultValue = default (T))
    where T : struct
  {
    string switchValue = CmdParser.GetSwitchValue(args, switchName);
    if (string.IsNullOrEmpty(switchValue))
      return defaultValue;
    T result;
    if (!Enum.TryParse<T>(switchValue, true, out result))
      throw new InvalidOperationException($"Invalid argument \"{switchName}\".");
    return result;
  }

  public static string AddDashesIfRequired(string switchName)
  {
    if (!switchName.StartsWith("--"))
      switchName = "--" + switchName;
    return switchName;
  }
}
