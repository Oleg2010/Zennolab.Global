// Decompiled with JetBrains decompiler
// Type: Global.Plugins.PluginInfoModel
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.Plugins;

public class PluginInfoModel
{
  public bool IsPlugin { get; set; }

  public string PluginName { get; set; }

  public string PluginVersion { get; set; }

  public string AuthorEmail { get; set; }

  public string ForumLink { get; set; }

  public string PluginDescription { get; set; }

  public DateTime LastUpdate { get; set; }

  public string MinVersion { get; set; }

  public string PluginIconPath { get; set; }

  public bool ShowErrorsInLog { get; set; }
}
