// Decompiled with JetBrains decompiler
// Type: Global.Browser.StringToEnumConverter
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using ZennoLab.InterfacesLibrary.Enums.Browser;

#nullable disable
namespace Global.Browser;

public static class StringToEnumConverter
{
  public static ScreenOrientation GetScreenOrientationName(string orientation)
  {
    switch (orientation)
    {
      case "portrait-primary":
        return ScreenOrientation.PortraitPrimary;
      case "landscape-primary":
        return ScreenOrientation.LandscapePrimary;
      case "portrait-secondary":
        return ScreenOrientation.PortraitSecondary;
      case "landscape-secondary":
        return ScreenOrientation.LandscapeSecondary;
      default:
        throw new ArgumentOutOfRangeException(orientation, (object) orientation, "Wrong argument in StringToEnumConverter.GetScreenOrientationName");
    }
  }

  public static ScreenPreference GetScreenPrefName(string pref)
  {
    string lowerInvariant = pref.ToLowerInvariant();
    if (lowerInvariant != null)
    {
      switch (lowerInvariant.Length)
      {
        case 10:
          if (lowerInvariant == "screen_top")
            return ScreenPreference.Top;
          break;
        case 11:
          if (lowerInvariant == "screen_left")
            return ScreenPreference.Left;
          break;
        case 12:
          if (lowerInvariant == "screen_width")
            return ScreenPreference.Width;
          break;
        case 13:
          if (lowerInvariant == "screen_height")
            return ScreenPreference.Height;
          break;
        case 16 /*0x10*/:
          if (lowerInvariant == "screen_avail_top")
            return ScreenPreference.AvailTop;
          break;
        case 17:
          if (lowerInvariant == "screen_avail_left")
            return ScreenPreference.AvailLeft;
          break;
        case 18:
          switch (lowerInvariant[7])
          {
            case 'a':
              if (lowerInvariant == "screen_avail_width")
                return ScreenPreference.AvailWidth;
              break;
            case 'c':
              if (lowerInvariant == "screen_color_depth")
                return ScreenPreference.ColorDepth;
              break;
            case 'p':
              if (lowerInvariant == "screen_pixel_depth")
                return ScreenPreference.PixelDepth;
              break;
          }
          break;
        case 19:
          if (lowerInvariant == "screen_avail_height")
            return ScreenPreference.AvailHeight;
          break;
      }
    }
    throw new ArgumentOutOfRangeException(pref, (object) pref, "Wrong argument in StringToEnumConverter.GetScreenPrefName");
  }

  public static WindowPreference GetWindowPrefName(string pref)
  {
    string lowerInvariant = pref.ToLowerInvariant();
    if (lowerInvariant != null)
    {
      switch (lowerInvariant.Length)
      {
        case 15:
          switch (lowerInvariant[14])
          {
            case 'x':
              if (lowerInvariant == "window_screen_x")
                return WindowPreference.ScreenX;
              break;
            case 'y':
              if (lowerInvariant == "window_screen_y")
                return WindowPreference.ScreenY;
              break;
          }
          break;
        case 18:
          switch (lowerInvariant[7])
          {
            case 'i':
              if (lowerInvariant == "window_inner_width")
                return WindowPreference.InnerWidth;
              break;
            case 'o':
              if (lowerInvariant == "window_outer_width")
                return WindowPreference.OuterWidth;
              break;
          }
          break;
        case 19:
          switch (lowerInvariant[7])
          {
            case 'i':
              if (lowerInvariant == "window_inner_height")
                return WindowPreference.InnerHeight;
              break;
            case 'o':
              if (lowerInvariant == "window_outer_height")
                return WindowPreference.OuterHeight;
              break;
          }
          break;
        case 24:
          if (lowerInvariant == "window_outer_width_shift")
            return WindowPreference.OuterWidthShift;
          break;
        case 25:
          if (lowerInvariant == "window_outer_height_shift")
            return WindowPreference.OuterHeightShift;
          break;
      }
    }
    throw new ArgumentOutOfRangeException(pref, (object) pref, "Wrong argument in StringToEnumConverter.GetWindowPrefName");
  }

  public static NavigatorField GetHeaderName(string field)
  {
    string lowerInvariant = field.ToLowerInvariant();
    if (lowerInvariant != null)
    {
      switch (lowerInvariant.Length)
      {
        case 11:
          if (lowerInvariant == "http_accept")
            return NavigatorField.Accept;
          break;
        case 13:
          if (lowerInvariant == "http_referrer")
            return NavigatorField.Referrer;
          break;
        case 15:
          if (lowerInvariant == "http_user_agent")
            return NavigatorField.UserAgent;
          break;
        case 19:
          if (lowerInvariant == "http_accept_charset")
            return NavigatorField.AcceptCharset;
          break;
        case 20:
          switch (lowerInvariant[12])
          {
            case 'e':
              if (lowerInvariant == "http_accept_encoding")
                return NavigatorField.AcceptEncoding;
              break;
            case 'l':
              if (lowerInvariant == "http_accept_language")
                return NavigatorField.AcceptLanguage;
              break;
          }
          break;
        case 21:
          if (lowerInvariant == "http_user_agent_oscpu")
            return NavigatorField.OsCpu;
          break;
        case 22:
          if (lowerInvariant == "http_user_agent_vendor")
            return NavigatorField.Vendor;
          break;
        case 23:
          switch (lowerInvariant[16 /*0x10*/])
          {
            case 'a':
              if (lowerInvariant == "http_user_agent_appname")
                return NavigatorField.AppName;
              break;
            case 'b':
              if (lowerInvariant == "http_user_agent_buildid")
                return NavigatorField.BuildId;
              break;
            case 'p':
              if (lowerInvariant == "http_user_agent_product")
                return NavigatorField.Product;
              break;
          }
          break;
        case 24:
          switch (lowerInvariant[16 /*0x10*/])
          {
            case 'c':
              if (lowerInvariant == "http_user_agent_cpuclass")
                return NavigatorField.CpuClass;
              break;
            case 'l':
              if (lowerInvariant == "http_user_agent_language")
                return NavigatorField.Language;
              break;
            case 'p':
              if (lowerInvariant == "http_user_agent_platform")
                return NavigatorField.Platform;
              break;
          }
          break;
        case 25:
          switch (lowerInvariant[16 /*0x10*/])
          {
            case 'l':
              if (lowerInvariant == "http_user_agent_languages")
                return NavigatorField.Languages;
              break;
            case 'v':
              if (lowerInvariant == "http_user_agent_vendorsub")
                return NavigatorField.VendorSub;
              break;
            case 'w':
              if (lowerInvariant == "http_user_agent_webdriver")
                return NavigatorField.Webdriver;
              break;
          }
          break;
        case 26:
          switch (lowerInvariant[16 /*0x10*/])
          {
            case 'a':
              if (lowerInvariant == "http_user_agent_appversion")
                return NavigatorField.AppVersion;
              break;
            case 'd':
              if (lowerInvariant == "http_user_agent_donottrack")
                return NavigatorField.DoNotTrack;
              break;
            case 'p':
              if (lowerInvariant == "http_user_agent_productsub")
                return NavigatorField.ProductSub;
              break;
          }
          break;
        case 27:
          if (lowerInvariant == "http_user_agent_appcodename")
            return NavigatorField.AppCodeName;
          break;
        case 28:
          if (lowerInvariant == "http_user_agent_devicememory")
            return NavigatorField.DeviceMemory;
          break;
        case 30:
          switch (lowerInvariant[16 /*0x10*/])
          {
            case 'm':
              if (lowerInvariant == "http_user_agent_maxtouchpoints")
                return NavigatorField.MaxTouchPoints;
              break;
            case 'p':
              if (lowerInvariant == "http_user_agent_pointerenabled")
                return NavigatorField.PointerEnabled;
              break;
          }
          break;
        case 31 /*0x1F*/:
          switch (lowerInvariant[16 /*0x10*/])
          {
            case 'a':
              if (lowerInvariant == "http_user_agent_appminorversion")
                return NavigatorField.AppMinorVersion;
              break;
            case 'b':
              if (lowerInvariant == "http_user_agent_browserlanguage")
                return NavigatorField.BrowserLanguage;
              break;
          }
          break;
        case 32 /*0x20*/:
          switch (lowerInvariant[18])
          {
            case 'm':
              if (lowerInvariant == "http_user_agent_msmaxtouchpoints")
                return NavigatorField.MsMaxTouchPoints;
              break;
            case 'p':
              if (lowerInvariant == "http_user_agent_mspointerenabled")
                return NavigatorField.MsPointerEnabled;
              break;
          }
          break;
        case 35:
          if (lowerInvariant == "http_user_agent_hardwareconcurrency")
            return NavigatorField.HardwareConcurrency;
          break;
        case 42:
          if (lowerInvariant == "http_user_agent_msmanipulationviewsenabled")
            return NavigatorField.MsManipulationViewsEnabled;
          break;
      }
    }
    throw new ArgumentOutOfRangeException(field, (object) field, "Wrong argument in StringToEnumConverter.GetHeaderName");
  }
}
