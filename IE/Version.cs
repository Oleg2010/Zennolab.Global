// Decompiled with JetBrains decompiler
// Type: Global.IE.Version
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Microsoft.Win32;
using System;
using System.IO;

#nullable disable
namespace Global.IE;

public static class Version
{
  private static readonly object _syncObject = new object();
  private static int _ieVersion;

  public static string GetIeVersion()
  {
    try
    {
      RegistryKey dkey1 = Registry.LocalMachine.OpenSubKey("Software\\Microsoft\\Internet Explorer");
      if (dkey1 != null)
        return Version.GetVersionFromRegistry(dkey1);
      RegistryKey dkey2 = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Internet Explorer");
      if (dkey2 != null)
        return Version.GetVersionFromRegistry(dkey2);
    }
    catch (Exception ex)
    {
      Version._ieVersion = 8;
      return Version._ieVersion.ToString();
    }
    Version._ieVersion = 8;
    return Version._ieVersion.ToString();
  }

  public static void ForceFeaturesToCurrentVersion(string path)
  {
    try
    {
      string[] files = Directory.GetFiles(path, "*.exe");
      RegistryKey registryKey1 = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Internet Explorer\\Main\\FeatureControl", true);
      if (registryKey1 == null)
        return;
      RegistryKey registryKey2;
      try
      {
        registryKey2 = registryKey1.OpenSubKey("FEATURE_BROWSER_EMULATION", true);
      }
      catch (Exception ex)
      {
        registryKey2 = registryKey1.CreateSubKey("FEATURE_BROWSER_EMULATION");
      }
      if (registryKey2 == null)
        registryKey2 = registryKey1.CreateSubKey("FEATURE_BROWSER_EMULATION");
      foreach (string fileName in files)
      {
        FileInfo fileInfo = new FileInfo(fileName);
        if (registryKey2 != null)
        {
          registryKey2.SetValue(fileInfo.Name, (object) (Version._ieVersion * 1111), RegistryValueKind.DWord);
          registryKey2.SetValue(fileInfo.Name.Replace(fileInfo.Extension, string.Empty), (object) (Version._ieVersion * 1111), RegistryValueKind.DWord);
        }
      }
    }
    catch
    {
    }
  }

  private static string GetVersionFromRegistry(RegistryKey dkey)
  {
    string versionFromRegistry = dkey.GetValue(nameof (Version)).ToString();
    Version._ieVersion = Convert.ToInt32(versionFromRegistry.Split('.')[0]);
    return versionFromRegistry;
  }

  public static int IeMajorVersion
  {
    get
    {
      lock (Version._syncObject)
        return Version._ieVersion;
    }
  }
}
