// Decompiled with JetBrains decompiler
// Type: Global.LinkGenerator
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.Config;
using Global.EnumTypes;
using System;
using System.Diagnostics;

#nullable disable
namespace Global;

public static class LinkGenerator
{
  private const string KAYAKO_DOMAIN = "zennolab.kayako.com";
  private static string _locale = CommonConfig.Instance.ProductLocale;
  private static string _version = CommonConfig.Instance.ProductVersion;

  private static string LinkLocale { get; set; }

  private static string LinkLocaleUpper { get; set; }

  private static string KayakoLocale { get; set; }

  private static string LinkVersion { get; set; }

  private static string LinkVariant { get; set; }

  private static string LinkSoftware { get; set; }

  static LinkGenerator()
  {
    switch (LinkGenerator._locale)
    {
      case "RU":
        LinkGenerator.LinkLocale = "ru";
        LinkGenerator.LinkLocaleUpper = "RU";
        LinkGenerator.KayakoLocale = "ru";
        break;
      case "EN":
        LinkGenerator.LinkLocale = "en";
        LinkGenerator.LinkLocaleUpper = "EN";
        LinkGenerator.KayakoLocale = "en";
        break;
      case "CN":
        LinkGenerator.LinkLocale = "zh";
        LinkGenerator.LinkLocaleUpper = "ZH";
        LinkGenerator.KayakoLocale = "zh-cn";
        break;
    }
    LinkGenerator.LinkVersion = Version.Parse(LinkGenerator._version).Major.ToString();
    LinkGenerator.LinkVariant = "pro";
    LinkGenerator.LinkSoftware = Variables.IsZennoDroid ? (Variables.IsProjectMaker ? "droidpm" : "droid") : (Variables.IsProjectMaker ? "pm" : "zp");
  }

  public static string GetKayakoLink(string articleName)
  {
    return $"https://zennolab.kayako.com/{LinkGenerator.KayakoLocale}/article/{articleName}?utm_source={LinkGenerator.LinkSoftware}{LinkGenerator.LinkVersion}:{LinkGenerator.LinkVariant}&utm_medium=interface&utm_campaign={LinkGenerator.LinkLocale}-hint";
  }

  public static string GetZennoLink(string linkName)
  {
    return $"https://zenno.link/{LinkGenerator.LinkLocale}-{LinkGenerator.LinkSoftware}{LinkGenerator.LinkVersion}-{LinkGenerator.LinkVariant}-{linkName}";
  }

  public static string GetZennoHelpLink(HelpLinks helpLink)
  {
    return "https://zenno.link/" + $"{LinkGenerator.LinkLocaleUpper}_{helpLink}";
  }

  public static void GoToBrowser(string link) => Process.Start(link);

  public static void GoToBrowser(HelpLinks helpLink)
  {
    LinkGenerator.GoToBrowser(LinkGenerator.GetZennoHelpLink(helpLink));
  }
}
