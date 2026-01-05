// Decompiled with JetBrains decompiler
// Type: Global.SettingsManager.SettingsDataSubGroup
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.XtraEditors;

#nullable disable
namespace Global.SettingsManager;

public class SettingsDataSubGroup
{
  public string GroupName { get; protected set; }

  public string SubGroupName { get; protected set; }

  public SettingsDataSubGroup(string groupName, string subGroupName)
  {
    this.GroupName = groupName;
    this.SubGroupName = subGroupName;
  }

  public T ReadSettings<T>(string settingsName, object defaultValue)
  {
    return GlobalSettings.Settings.ReadSetting<T>(this.GroupName, this.SubGroupName, settingsName, defaultValue);
  }

  public void WriteSettings(string settingsName, object val)
  {
    GlobalSettings.Settings.WriteSetting(this.GroupName, this.SubGroupName, settingsName, val);
  }

  public void Bind<T>(BaseEdit control, string name, object defaultValue = null)
  {
    GlobalSettings.Settings.Bind<T>(control, this.GroupName, this.SubGroupName, name, defaultValue);
  }
}
