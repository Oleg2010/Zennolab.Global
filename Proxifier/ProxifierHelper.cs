// Decompiled with JetBrains decompiler
// Type: Global.Proxifier.ProxifierHelper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Microsoft.Win32;
using NLog;
using System;

#nullable disable
namespace Global.Proxifier;

public static class ProxifierHelper
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();

  public static void UpdateSettings()
  {
    try
    {
      RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("SOFTWARE\\Initex\\Proxifier\\Settings", RegistryKeyPermissionCheck.ReadWriteSubTree);
      if (registryKey == null)
        return;
      object obj = registryKey.GetValue("NonexclusiveManualRules");
      if (obj != null && (int) obj == 1)
        return;
      registryKey.SetValue("NonexclusiveManualRules", (object) 1, RegistryValueKind.DWord);
    }
    catch (Exception ex)
    {
      ProxifierHelper._log.Trace(ex, "Error in ProxifierHelper.UpdateSettings");
    }
  }
}
