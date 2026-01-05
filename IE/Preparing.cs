// Decompiled with JetBrains decompiler
// Type: Global.IE.Preparing
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Microsoft.Win32;
using System;
using System.Collections.Generic;

#nullable disable
namespace Global.IE;

public class Preparing
{
  public static Condition ManageScriptDebugger(ActionType at)
  {
    try
    {
      RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Internet Explorer\\Main", RegistryKeyPermissionCheck.ReadWriteSubTree);
      if (registryKey != null)
      {
        string str = registryKey.GetValue("Disable Script Debugger", (object) "nothing").ToString();
        switch (at)
        {
          case ActionType.On:
            if (str.ToLower() == "yes")
            {
              registryKey.SetValue("Disable Script Debugger", (object) "no", RegistryValueKind.String);
              break;
            }
            break;
          case ActionType.Off:
            if (str.Length == 2)
            {
              registryKey.SetValue("Disable Script Debugger", (object) "yes", RegistryValueKind.String);
              break;
            }
            break;
          case ActionType.GetStatus:
            return str.Length == 2 ? Condition.On : Condition.Off;
        }
      }
    }
    catch
    {
    }
    return Condition.Undefined;
  }

  public static Condition ManageExplorerBeep(ActionType at)
  {
    try
    {
      RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("AppEvents\\Schemes\\Apps\\Explorer\\Navigating\\.Current", RegistryKeyPermissionCheck.ReadWriteSubTree);
      if (registryKey != null)
      {
        string str1 = registryKey.GetValue("", (object) "nothing").ToString();
        switch (at)
        {
          case ActionType.On:
            string str2 = registryKey.GetValue("ZL").ToString();
            if (!string.IsNullOrEmpty(str2))
            {
              registryKey.SetValue("", (object) str2, RegistryValueKind.String);
              break;
            }
            break;
          case ActionType.Off:
            registryKey.SetValue("ZL", (object) str1, RegistryValueKind.String);
            registryKey.SetValue("", (object) "", RegistryValueKind.String);
            break;
          case ActionType.GetStatus:
            return !string.IsNullOrEmpty(str1) ? Condition.On : Condition.Off;
        }
      }
    }
    catch
    {
    }
    return Condition.Undefined;
  }

  public static Condition ManageErrorReporting(ActionType at)
  {
    try
    {
      switch (at)
      {
        case ActionType.On:
          ErrorReporting.EnableErrorReporting();
          break;
        case ActionType.Off:
          ErrorReporting.DisableErrorReporting(new List<string>());
          break;
        case ActionType.GetStatus:
          RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\ControlSet001\\Control\\Windows", false);
          return registryKey != null && Convert.ToInt32(registryKey.GetValue("ErrorMode")) == 0 ? Condition.On : Condition.Off;
      }
    }
    catch
    {
    }
    return Condition.Undefined;
  }

  public static Condition ManageUnsafeElements(ActionType at)
  {
    return Preparing.ManageZones(at, "1609", 3, 0);
  }

  public static Condition ManageShowFilePath(ActionType at)
  {
    return Preparing.ManageZones(at, "160A", 3, 0);
  }

  public static Condition ManageSmartScreen(ActionType at)
  {
    return Preparing.ManageZones(at, "2301", 3, 0);
  }

  public static Condition ManageZones(ActionType at, string name, int valueOff, int valueOn)
  {
    try
    {
      RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Internet Settings\\Zones\\3", RegistryKeyPermissionCheck.ReadWriteSubTree);
      if (registryKey != null)
      {
        switch (at)
        {
          case ActionType.On:
            registryKey.SetValue(name, (object) valueOn, RegistryValueKind.DWord);
            break;
          case ActionType.Off:
            registryKey.SetValue(name, (object) valueOff, RegistryValueKind.DWord);
            break;
          case ActionType.GetStatus:
            try
            {
              if (registryKey.GetValue(name, (object) "nothing").ToString() == valueOff.ToString())
                return Condition.Off;
            }
            catch
            {
            }
            return Condition.On;
        }
      }
    }
    catch
    {
    }
    return Condition.Undefined;
  }
}
