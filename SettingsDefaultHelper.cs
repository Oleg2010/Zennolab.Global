// Decompiled with JetBrains decompiler
// Type: Global.SettingsDefaultHelper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Drawing;

#nullable disable
namespace Global;

public class SettingsDefaultHelper
{
  public const string DefaultCSharpFontName = "Consolas";
  public const int DefaultCSharpFontSize = 10;
  public const int DEFAULT_CONNECTION_POOL_LIMIT = 2000;
  public const string DefaultOldCSharpFontName = "Lucida Console";
  public const int DefaultOLDCSharpFontSize = 8;

  public static Font LoadCSharpFont()
  {
    string familyName = GlobalSettings.Settings.ReadSetting<string>("ProjectMaker", "ProjectEditor", "CSharpFont", (object) "Consolas");
    int emSize = GlobalSettings.Settings.ReadSetting<int>("ProjectMaker", "ProjectEditor", "CSharpFontSize", (object) 10);
    if (familyName == "Lucida Console" && emSize == 8 && !GlobalSettings.Settings.ReadSetting<bool>("ProjectMaker", "ProjectEditor", "CSharpDefaultFontChanged", (object) false))
    {
      Font font = SettingsDefaultHelper.ResetCSharpFontToDefault();
      familyName = font.Name;
      emSize = (int) font.Size;
    }
    GlobalSettings.Settings.WriteSetting("ProjectMaker", "ProjectEditor", "CSharpDefaultFontChanged", (object) true);
    try
    {
      return new Font(familyName, (float) emSize);
    }
    catch
    {
      return SettingsDefaultHelper.ResetCSharpFontToDefault();
    }
  }

  public static Font ResetCSharpFontToDefault()
  {
    GlobalSettings.Settings.WriteSetting("ProjectMaker", "ProjectEditor", "CSharpFont", (object) "Consolas");
    GlobalSettings.Settings.WriteSetting("ProjectMaker", "ProjectEditor", "CSharpFontSize", (object) 10);
    return new Font("Consolas", 10f);
  }
}
