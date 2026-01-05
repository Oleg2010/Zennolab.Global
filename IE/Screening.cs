// Decompiled with JetBrains decompiler
// Type: Global.IE.Screening
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Text.RegularExpressions;

#nullable disable
namespace Global.IE;

public class Screening
{
  public static string StringMacrosScreening(string str)
  {
    str = str ?? string.Empty;
    return Regex.Replace(Regex.Replace(Regex.Replace(str, "(\\{\\-)", "{ -"), "(\\-\\|\\-)", "- | -"), "(\\-\\})", "- }");
  }
}
