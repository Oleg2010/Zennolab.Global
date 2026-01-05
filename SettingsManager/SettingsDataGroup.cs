// Decompiled with JetBrains decompiler
// Type: Global.SettingsManager.SettingsDataGroup
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.XtraEditors;

#nullable disable
namespace Global.SettingsManager;

public class SettingsDataGroup
{
  public string GroupName { get; protected set; }

  public SettingsDataGroup(string groupName) => this.GroupName = groupName;

  public T ReadSettings<T>(string subGroupName, string settingsName, object defaultValue)
  {
    return GlobalSettings.Settings.ReadSetting<T>(this.GroupName, subGroupName, settingsName, defaultValue);
  }

  public void WriteSettings(string subGroupName, string settingsName, object val)
  {
    GlobalSettings.Settings.WriteSetting(this.GroupName, subGroupName, settingsName, val);
  }

  public void Bind<T>(BaseEdit control, string subGroup, string name, object defaultValue = null)
  {
    GlobalSettings.Settings.Bind<T>(control, this.GroupName, subGroup, name, defaultValue);
  }
}
