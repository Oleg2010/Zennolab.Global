// Decompiled with JetBrains decompiler
// Type: Global.SettingsManager.SettingsLocationManager
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.SettingsManager.Enums;
using NLog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;

#nullable disable
namespace Global.SettingsManager;

public class SettingsLocationManager
{
  private static readonly Lazy<SettingsLocationManager> _instance = new Lazy<SettingsLocationManager>((Func<SettingsLocationManager>) (() => new SettingsLocationManager()));
  private static Logger _log = LogManager.GetCurrentClassLogger();
  private string _baseLocation;

  protected SettingsLocationManager()
  {
    Assembly assembly = Assembly.GetEntryAssembly();
    if ((object) assembly == null)
      assembly = Assembly.GetExecutingAssembly();
    this._baseLocation = Path.GetDirectoryName(new Uri(assembly.CodeBase).LocalPath);
  }

  public static SettingsLocationManager Instance => SettingsLocationManager._instance.Value;

  public string BaseLocation => this._baseLocation;

  public void Init(Products product, int majorVersion)
  {
    this._baseLocation = SettingsLocation.GetSettingsLocation(product, majorVersion);
    this.CreateDirectoryIfNotExists(this._baseLocation);
  }

  public void Init(string path)
  {
    this._baseLocation = path;
    this.CreateDirectoryIfNotExists(this._baseLocation);
  }

  public string GetLocation(SettingsType type)
  {
    string path = Path.Combine(this._baseLocation, type.ToString());
    if (type == SettingsType.ExternalAssemblies)
    {
      Assembly assembly = Assembly.GetEntryAssembly();
      if ((object) assembly == null)
        assembly = Assembly.GetExecutingAssembly();
      path = Path.Combine(Path.GetDirectoryName(new Uri(assembly.CodeBase).LocalPath), type.ToString());
    }
    this.CreateDirectoryIfNotExists(path);
    return $"{path}\\";
  }

  public string GetFilePath(SettingsType type, string fileName)
  {
    return Path.Combine(this.GetLocation(type), fileName);
  }

  private void CreateDirectoryIfNotExists(string path)
  {
    if (Directory.Exists(path))
      return;
    Directory.CreateDirectory(path);
  }

  public static string[] InitFromCommandArguments(string[] args)
  {
    List<string> list = ((IEnumerable<string>) args).ToList<string>();
    int index = list.FindIndex((Predicate<string>) (s => s.Equals("-sp", StringComparison.OrdinalIgnoreCase)));
    if (index < 0 || list.Count - 1 == index)
      throw new Exception("arguments is invalid");
    string path = list[index + 1];
    list.RemoveRange(index, 2);
    SettingsLocationManager.Instance.Init(path);
    return args;
  }
}
