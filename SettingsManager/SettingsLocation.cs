// Decompiled with JetBrains decompiler
// Type: Global.SettingsManager.SettingsLocation
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.SettingsManager.Enums;
using System;

#nullable disable
namespace Global.SettingsManager;

public class SettingsLocation
{
  public static readonly string AppDataFolder = $"{Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)}\\ZennoLab";

  public static string GetSettingsLocation(Products product)
  {
    return $"{SettingsLocation.AppDataFolder}\\{product.ToString("G")}";
  }

  public static string GetSettingsLocation(Products product, int majorVersion)
  {
    return $"{SettingsLocation.AppDataFolder}\\{product.ToString("G")}\\{(majorVersion < 0 ? (object) "Debug" : (object) majorVersion.ToString())}";
  }

  public static string GetSettingsLocation(
    Products product,
    int majorVersion,
    Components component)
  {
    return $"{SettingsLocation.GetSettingsLocation(product, majorVersion)}\\{component.ToString("G")}";
  }

  public static string GetSettingsLocation(
    Products product,
    int majorVersion,
    Components component,
    string subComponent)
  {
    return $"{SettingsLocation.GetSettingsLocation(product, majorVersion)}\\{component.ToString("G")}\\{subComponent}";
  }

  public static string GetConfigsLocation()
  {
    return $"{Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData)}\\ZennoLab\\Configs";
  }

  public static string GetSettingsLocation(Products product, int majorVersion, SettingsType type)
  {
    return $"{SettingsLocation.GetSettingsLocation(product, majorVersion)}\\{type.ToString("G")}";
  }
}
