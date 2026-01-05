// Decompiled with JetBrains decompiler
// Type: Global.FlagChecker
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.SettingsManager;
using Global.SettingsManager.Enums;
using System.Collections.Generic;
using System.IO;

#nullable disable
namespace Global;

public static class FlagChecker
{
  private static Dictionary<string, bool> _flagsDictionary = new Dictionary<string, bool>(2);

  public static bool CheckFlag(
    string program,
    string flag,
    bool createFlag = true,
    bool saveCurrentCondition = true)
  {
    string str = $"{program}_{flag}";
    string filePath = SettingsLocationManager.Instance.GetFilePath(SettingsType.Settings, str);
    bool flag1 = !File.Exists(filePath);
    try
    {
      if (flag1 & createFlag)
      {
        using (File.Create(filePath))
          ;
      }
    }
    catch
    {
    }
    if (FlagChecker._flagsDictionary.ContainsKey(str))
      return FlagChecker._flagsDictionary[str];
    if (saveCurrentCondition && !FlagChecker._flagsDictionary.ContainsKey(str))
      FlagChecker._flagsDictionary.Add(str, flag1);
    return flag1;
  }
}
