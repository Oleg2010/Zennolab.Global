// Decompiled with JetBrains decompiler
// Type: Global.SettingsManager.SettingsDataEventArgs
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.SettingsManager;

[Serializable]
public class SettingsDataEventArgs : EventArgs
{
  public SettingsDataEventArgs(string mainGroup, string subGroup, string name, object value)
  {
    this.MainGroup = mainGroup;
    this.SubGroup = subGroup;
    this.Name = name;
    this.Value = value;
  }

  public string MainGroup { get; }

  public string SubGroup { get; }

  public string Name { get; }

  public object Value { get; }
}
