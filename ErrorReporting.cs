// Decompiled with JetBrains decompiler
// Type: Global.ErrorReporting
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using ZennoLab.LogLibrary;

#nullable disable
namespace Global;

public class ErrorReporting
{
  [DllImport("faultrep.dll", EntryPoint = "AddERExcludedApplication", CharSet = CharSet.Unicode)]
  public static extern bool AddWERExcludedApplication(string procName);

  public static void DisableErrorReporting(List<string> procNames)
  {
    try
    {
      RegistryKey registryKey1 = Registry.LocalMachine.OpenSubKey("SYSTEM\\ControlSet001\\Control\\Windows", true);
      if (registryKey1 != null)
      {
        registryKey1.SetValue("ErrorMode", (object) 2, RegistryValueKind.DWord);
        registryKey1.Close();
      }
      RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\Windows Error Reporting", true);
      if (registryKey2 != null)
      {
        registryKey2.SetValue("DontShowUI", (object) 1, RegistryValueKind.DWord);
        registryKey2.Close();
      }
      RegistryKey registryKey3 = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\Windows\\Windows Error Reporting", true);
      if (registryKey3 != null)
      {
        registryKey3.SetValue("DontShowUI", (object) 1, RegistryValueKind.DWord);
        registryKey3.Close();
      }
      foreach (string procName in procNames)
        ErrorReporting.AddWERExcludedApplication(procName);
    }
    catch (Exception ex)
    {
      InternalError.PutError(InternalErrorStruct.ErrorType.Error, "Disable error report", ex.Message, "ZennoPoster");
    }
  }

  public static void EnableErrorReporting()
  {
    try
    {
      RegistryKey registryKey1 = Registry.LocalMachine.OpenSubKey("SYSTEM\\ControlSet001\\Control\\Windows", true);
      if (registryKey1 != null)
      {
        registryKey1.SetValue("ErrorMode", (object) 0, RegistryValueKind.DWord);
        registryKey1.Close();
      }
      RegistryKey registryKey2 = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Windows\\Windows Error Reporting", true);
      if (registryKey2 != null)
      {
        registryKey2.SetValue("DontShowUI", (object) 0, RegistryValueKind.DWord);
        registryKey2.Close();
      }
      RegistryKey registryKey3 = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\Windows\\Windows Error Reporting", true);
      if (registryKey3 == null)
        return;
      registryKey3.SetValue("DontShowUI", (object) 0, RegistryValueKind.DWord);
      registryKey3.Close();
    }
    catch (Exception ex)
    {
      InternalError.PutError(InternalErrorStruct.ErrorType.Error, "Disable error report", ex.Message, "ZennoPoster");
    }
  }
}
