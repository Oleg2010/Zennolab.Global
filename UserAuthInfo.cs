// Decompiled with JetBrains decompiler
// Type: Global.UserAuthInfo
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.Config;
using Microsoft.Win32;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Global;

public class UserAuthInfo
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  private static readonly string _regPath = (string) null;

  public static string RegPathToVariant => UserAuthInfo._regPath;

  public static string Locale { get; private set; }

  public static string Manufacturer { get; private set; }

  public static string Variant { get; private set; }

  public static string Version2 { get; private set; }

  static UserAuthInfo()
  {
    UserAuthInfo.Manufacturer = CommonConfig.Instance.Manufacturer;
    UserAuthInfo.Locale = CommonConfig.Instance.ProductLocale;
    UserAuthInfo.Variant = CommonConfig.Instance.ProductVariant;
    if (!string.IsNullOrEmpty(CommonConfig.Instance.ProductSuffix))
      UserAuthInfo.Variant = $"{UserAuthInfo.Variant} {CommonConfig.Instance.ProductSuffix}";
    UserAuthInfo.Version2 = CommonConfig.Instance.ProductVersion;
    UserAuthInfo._regPath = $"SOFTWARE\\{UserAuthInfo.Manufacturer}\\{UserAuthInfo.Locale}\\{UserAuthInfo.Variant}";
  }

  public static bool StoreAuthInfoToRegistry(
    string manufacturer,
    string login,
    string passwordHash,
    bool forceReplaceOld = false)
  {
    try
    {
      if (UserAuthInfo._regPath != null)
      {
        RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(UserAuthInfo._regPath, true) ?? Registry.CurrentUser.CreateSubKey(UserAuthInfo._regPath);
        if (registryKey == null)
          return false;
        registryKey.SetValue(nameof (login), (object) login);
        registryKey.SetValue(nameof (passwordHash), (object) passwordHash);
        registryKey.Close();
      }
      RegistryKey registryKey1 = Registry.CurrentUser.OpenSubKey("SOFTWARE");
      if (registryKey1 == null)
        return false;
      RegistryKey registryKey2 = ((IEnumerable<string>) registryKey1.GetSubKeyNames()).Contains<string>(manufacturer) ? Registry.CurrentUser.OpenSubKey("SOFTWARE\\" + manufacturer, true) : Registry.CurrentUser.CreateSubKey("SOFTWARE\\" + manufacturer);
      if (registryKey2 == null)
        return false;
      if (string.IsNullOrEmpty(registryKey2.GetValue(nameof (login)) as string) | forceReplaceOld)
      {
        registryKey2.SetValue(nameof (login), (object) login);
        registryKey2.SetValue(nameof (passwordHash), (object) passwordHash);
      }
      registryKey2.Close();
      return true;
    }
    catch (Exception ex)
    {
      UserAuthInfo._log.Debug(ex, nameof (StoreAuthInfoToRegistry));
      return false;
    }
  }

  public static bool GetAuthInfoFromRegistry(
    string manufacturer,
    out string login,
    out string passwordHash)
  {
    login = string.Empty;
    passwordHash = string.Empty;
    try
    {
      if (UserAuthInfo._regPath != null)
      {
        RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(UserAuthInfo._regPath);
        if (registryKey != null)
        {
          login = registryKey.GetValue(nameof (login)) as string;
          passwordHash = registryKey.GetValue(nameof (passwordHash)) as string;
        }
        if (!string.IsNullOrEmpty(passwordHash))
          return true;
      }
      RegistryKey registryKey1 = Registry.CurrentUser.OpenSubKey("SOFTWARE\\" + manufacturer, true);
      if (registryKey1 == null)
        return false;
      login = registryKey1.GetValue(nameof (login)) as string;
      passwordHash = registryKey1.GetValue(nameof (passwordHash)) as string;
      return true;
    }
    catch (Exception ex)
    {
      UserAuthInfo._log.Debug(ex, nameof (GetAuthInfoFromRegistry));
      return false;
    }
  }

  public static List<string> GetOldProductInstallPaths()
  {
    List<string> productInstallPaths = new List<string>();
    try
    {
      Version version = new Version(UserAuthInfo.Version2);
      string name1 = $"SOFTWARE\\{UserAuthInfo.Manufacturer}\\{UserAuthInfo.Locale}\\{UserAuthInfo.Variant}";
      string name2 = $"SOFTWARE\\{UserAuthInfo.Manufacturer}\\{UserAuthInfo.Variant}";
      UserAuthInfo._log.Debug("GetOldProductInstallPaths: version = " + UserAuthInfo.Version2);
      UserAuthInfo._log.Debug($"GetOldProductInstallPaths: otherRegistryPath = {name1}, oldRegistryPath = {name2}");
      using (RegistryKey registryKey1 = Registry.CurrentUser.OpenSubKey(name1))
      {
        if (registryKey1 != null)
        {
          foreach (string subKeyName in registryKey1.GetSubKeyNames())
          {
            using (RegistryKey registryKey2 = registryKey1.OpenSubKey(subKeyName))
            {
              if (registryKey2 != null)
              {
                if (!(registryKey2.GetValue("Version") is string str1))
                  str1 = "";
                string input = str1;
                string str2 = registryKey2.GetValue("InstallDir") as string;
                if (!string.IsNullOrEmpty(input))
                {
                  if (!string.IsNullOrEmpty(str2))
                  {
                    Version result;
                    if (Version.TryParse(input, out result))
                    {
                      string str3 = (string) registryKey2.GetValue("Locale");
                      if (version > result)
                      {
                        if (UserAuthInfo.Locale.ToLower() == str3?.ToLower())
                          productInstallPaths.Add(str2);
                      }
                    }
                  }
                }
              }
            }
          }
        }
      }
      using (RegistryKey registryKey = Registry.CurrentUser.OpenSubKey(name2))
      {
        if (registryKey != null)
        {
          if (!(registryKey.GetValue("Version") is string str4))
            str4 = "";
          string input = str4;
          string str5 = registryKey.GetValue("Locale") as string;
          string str6 = registryKey.GetValue("InstallDir") as string;
          if (!string.IsNullOrEmpty(input))
          {
            if (!string.IsNullOrEmpty(str6))
            {
              Version result;
              if (Version.TryParse(input, out result))
              {
                string str7 = $"{str6}\\{UserAuthInfo.Variant}";
                if (version > result)
                {
                  if (UserAuthInfo.Locale.ToLower() == str5?.ToLower())
                    productInstallPaths.Add(str7);
                }
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      UserAuthInfo._log.Debug(ex, "Error in GetOldProductInstallPaths");
    }
    return productInstallPaths;
  }
}
