// Decompiled with JetBrains decompiler
// Type: Global.Browser.BrowserTypeDescription
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.Properties;
using ZennoLab.InterfacesLibrary.Enums.Browser;

#nullable disable
namespace Global.Browser;

public class BrowserTypeDescription
{
  private const string CROMIUM_FROM_ZB_BROWSER_STRING = "Chromium from ZennoBrowser (beta)";
  private const string CROMIUM_BROWSER_STRING = "Chromium";
  private const string CEF_BROWSER_STRING = "CEF (Chrome)";
  private static readonly string WITHOUT_BROWSER_STRING = ZennoLab_GlobalStringResources.без_браузера;

  public static bool CanShowBrowserTypeForProjectSettings(BrowserType type)
  {
    return type != BrowserType.WithoutBrowser && type != BrowserType.ChromiumFromZB;
  }

  public static string GetBrowserTypeDescription(BrowserType type)
  {
    switch (type)
    {
      case BrowserType.WithoutBrowser:
        return BrowserTypeDescription.WITHOUT_BROWSER_STRING;
      case BrowserType.Chrome:
        return "CEF (Chrome)";
      case BrowserType.Chromium:
        return "Chromium";
      case BrowserType.ChromiumFromZB:
        return "Chromium from ZennoBrowser (beta)";
      default:
        return type.ToString();
    }
  }
}
