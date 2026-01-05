// Decompiled with JetBrains decompiler
// Type: Global.Browser.EnumToStringConverter
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using ZennoLab.InterfacesLibrary.Enums.Browser;

#nullable disable
namespace Global.Browser;

public static class EnumToStringConverter
{
  public static string GetScreenOrientationName(ScreenOrientation orientation)
  {
    string screenOrientationName = string.Empty;
    switch (orientation)
    {
      case ScreenOrientation.PortraitPrimary:
        screenOrientationName = "portrait-primary";
        break;
      case ScreenOrientation.LandscapePrimary:
        screenOrientationName = "landscape-primary";
        break;
      case ScreenOrientation.PortraitSecondary:
        screenOrientationName = "portrait-secondary";
        break;
      case ScreenOrientation.LandscapeSecondary:
        screenOrientationName = "landscape-secondary";
        break;
    }
    return screenOrientationName;
  }

  public static string GetScreenPrefName(ScreenPreference pref)
  {
    string screenPrefName = string.Empty;
    switch (pref)
    {
      case ScreenPreference.Width:
        screenPrefName = "screen_width";
        break;
      case ScreenPreference.Height:
        screenPrefName = "screen_height";
        break;
      case ScreenPreference.PixelDepth:
        screenPrefName = "screen_pixel_depth";
        break;
      case ScreenPreference.AvailWidth:
        screenPrefName = "screen_avail_width";
        break;
      case ScreenPreference.AvailHeight:
        screenPrefName = "screen_avail_height";
        break;
      case ScreenPreference.AvailLeft:
        screenPrefName = "screen_avail_left";
        break;
      case ScreenPreference.AvailTop:
        screenPrefName = "screen_avail_top";
        break;
      case ScreenPreference.Left:
        screenPrefName = "screen_left";
        break;
      case ScreenPreference.Top:
        screenPrefName = "screen_top";
        break;
      case ScreenPreference.ColorDepth:
        screenPrefName = "screen_color_depth";
        break;
    }
    return screenPrefName;
  }

  public static string GetWindowPrefName(WindowPreference pref)
  {
    string windowPrefName = string.Empty;
    switch (pref)
    {
      case WindowPreference.InnerWidth:
        windowPrefName = "window_inner_width";
        break;
      case WindowPreference.InnerHeight:
        windowPrefName = "window_inner_height";
        break;
      case WindowPreference.OuterWidth:
        windowPrefName = "window_outer_width";
        break;
      case WindowPreference.OuterHeight:
        windowPrefName = "window_outer_height";
        break;
      case WindowPreference.ScreenX:
        windowPrefName = "window_screen_x";
        break;
      case WindowPreference.ScreenY:
        windowPrefName = "window_screen_y";
        break;
      case WindowPreference.OuterWidthShift:
        windowPrefName = "window_outer_width_shift";
        break;
      case WindowPreference.OuterHeightShift:
        windowPrefName = "window_outer_height_shift";
        break;
    }
    return windowPrefName;
  }

  public static string GetHeaderName(NavigatorField field)
  {
    string headerName = string.Empty;
    switch (field)
    {
      case NavigatorField.Accept:
        headerName = "http_accept";
        break;
      case NavigatorField.AcceptCharset:
        headerName = "http_accept_charset";
        break;
      case NavigatorField.AcceptEncoding:
        headerName = "http_accept_encoding";
        break;
      case NavigatorField.AcceptLanguage:
        headerName = "http_accept_language";
        break;
      case NavigatorField.Referrer:
        headerName = "http_referrer";
        break;
      case NavigatorField.UserAgent:
        headerName = "http_user_agent";
        break;
      case NavigatorField.AppCodeName:
        headerName = "http_user_agent_appcodename";
        break;
      case NavigatorField.AppName:
        headerName = "http_user_agent_appname";
        break;
      case NavigatorField.AppVersion:
        headerName = "http_user_agent_appversion";
        break;
      case NavigatorField.Language:
        headerName = "http_user_agent_language";
        break;
      case NavigatorField.Platform:
        headerName = "http_user_agent_platform";
        break;
      case NavigatorField.OsCpu:
        headerName = "http_user_agent_oscpu";
        break;
      case NavigatorField.Vendor:
        headerName = "http_user_agent_vendor";
        break;
      case NavigatorField.Product:
        headerName = "http_user_agent_product";
        break;
      case NavigatorField.VendorSub:
        headerName = "http_user_agent_vendorsub";
        break;
      case NavigatorField.ProductSub:
        headerName = "http_user_agent_productsub";
        break;
      case NavigatorField.BuildId:
        headerName = "http_user_agent_buildid";
        break;
      case NavigatorField.DoNotTrack:
        headerName = "http_user_agent_donottrack";
        break;
      case NavigatorField.AppMinorVersion:
        headerName = "http_user_agent_appminorversion";
        break;
      case NavigatorField.CpuClass:
        headerName = "http_user_agent_cpuclass";
        break;
      case NavigatorField.BrowserLanguage:
        headerName = "http_user_agent_browserlanguage";
        break;
      case NavigatorField.MaxTouchPoints:
        headerName = "http_user_agent_maxtouchpoints";
        break;
      case NavigatorField.MsManipulationViewsEnabled:
        headerName = "http_user_agent_msmanipulationviewsenabled";
        break;
      case NavigatorField.MsMaxTouchPoints:
        headerName = "http_user_agent_msmaxtouchpoints";
        break;
      case NavigatorField.MsPointerEnabled:
        headerName = "http_user_agent_mspointerenabled";
        break;
      case NavigatorField.PointerEnabled:
        headerName = "http_user_agent_pointerenabled";
        break;
      case NavigatorField.Webdriver:
        headerName = "http_user_agent_webdriver";
        break;
      case NavigatorField.Languages:
        headerName = "http_user_agent_languages";
        break;
      case NavigatorField.HardwareConcurrency:
        headerName = "http_user_agent_hardwareconcurrency";
        break;
      case NavigatorField.DeviceMemory:
        headerName = "http_user_agent_devicememory";
        break;
    }
    return headerName;
  }

  public static string GetNavigatorField(NavigatorField field)
  {
    string navigatorField = string.Empty;
    switch (field)
    {
      case NavigatorField.UserAgent:
        navigatorField = "userAgent";
        break;
      case NavigatorField.AppCodeName:
        navigatorField = "appCodeName";
        break;
      case NavigatorField.AppName:
        navigatorField = "appName";
        break;
      case NavigatorField.AppVersion:
        navigatorField = "appVersion";
        break;
      case NavigatorField.Language:
        navigatorField = "language";
        break;
      case NavigatorField.MimeTypes:
        navigatorField = "mimeTypes";
        break;
      case NavigatorField.Platform:
        navigatorField = "platform";
        break;
      case NavigatorField.OsCpu:
        navigatorField = "oscpu";
        break;
      case NavigatorField.Vendor:
        navigatorField = "vendor";
        break;
      case NavigatorField.Product:
        navigatorField = "product";
        break;
      case NavigatorField.Plugins:
        navigatorField = "plugins";
        break;
      case NavigatorField.CookieEnabled:
        navigatorField = "cookieEnabled";
        break;
      case NavigatorField.JavaEnabled:
        navigatorField = "javaEnabled";
        break;
      case NavigatorField.OnLine:
        navigatorField = "onLine";
        break;
      case NavigatorField.Geolocation:
        navigatorField = "geolocation";
        break;
      case NavigatorField.VendorSub:
        navigatorField = "vendorSub";
        break;
      case NavigatorField.ProductSub:
        navigatorField = "productSub";
        break;
      case NavigatorField.BuildId:
        navigatorField = "buildID";
        break;
      case NavigatorField.DoNotTrack:
        navigatorField = "doNotTrack";
        break;
      case NavigatorField.MozPower:
        navigatorField = "mozPower";
        break;
      case NavigatorField.TaintEnabled:
        navigatorField = "taintEnabled";
        break;
      case NavigatorField.Vibrate:
        navigatorField = "vibrate";
        break;
      case NavigatorField.AddIdleObserver:
        navigatorField = "addIdleObserver";
        break;
      case NavigatorField.RemoveIdleObserver:
        navigatorField = "removeIdleObserver";
        break;
      case NavigatorField.RequestWakeLock:
        navigatorField = "requestWakeLock";
        break;
      case NavigatorField.GetDeviceStorage:
        navigatorField = "getDeviceStorage";
        break;
      case NavigatorField.GetDeviceStorages:
        navigatorField = "getDeviceStorages";
        break;
      case NavigatorField.RegisterContentHandler:
        navigatorField = "registerContentHandler";
        break;
      case NavigatorField.RegisterProtocolHandler:
        navigatorField = "registerProtocolHandler";
        break;
      case NavigatorField.MozIsLocallyAvailable:
        navigatorField = "mozIsLocallyAvailable";
        break;
      case NavigatorField.Battery:
        navigatorField = "battery";
        break;
      case NavigatorField.MozSms:
        navigatorField = "mozSms";
        break;
      case NavigatorField.MozMobileMessage:
        navigatorField = "mozMobileMessage";
        break;
      case NavigatorField.MozGetUserMediaDevices:
        navigatorField = "mozGetUserMediaDevices";
        break;
      case NavigatorField.MozGetUserMedia:
        navigatorField = "mozGetUserMedia";
        break;
      case NavigatorField.MozConnection:
        navigatorField = "mozConnection";
        break;
      case NavigatorField.MozCameras:
        navigatorField = "mozCameras";
        break;
      case NavigatorField.GetGamepads:
        navigatorField = "getGamepads";
        break;
      case NavigatorField.AppMinorVersion:
        navigatorField = "appMinorVersion";
        break;
      case NavigatorField.CpuClass:
        navigatorField = "cpuClass";
        break;
      case NavigatorField.BrowserLanguage:
        navigatorField = "browserLanguage";
        break;
      case NavigatorField.UserLanguage:
        navigatorField = "userLanguage";
        break;
      case NavigatorField.SystemLanguage:
        navigatorField = "systemLanguage";
        break;
      case NavigatorField.MaxTouchPoints:
        navigatorField = "maxTouchPoints";
        break;
      case NavigatorField.MsManipulationViewsEnabled:
        navigatorField = "msManipulationViewsEnabled";
        break;
      case NavigatorField.MsMaxTouchPoints:
        navigatorField = "msMaxTouchPoints";
        break;
      case NavigatorField.MsPointerEnabled:
        navigatorField = "msPointerEnabled";
        break;
      case NavigatorField.PointerEnabled:
        navigatorField = "pointerEnabled";
        break;
      case NavigatorField.MsSaveBlob:
        navigatorField = "msSaveBlob";
        break;
      case NavigatorField.MsSaveOrOpenBlob:
        navigatorField = "msSaveOrOpenBlob";
        break;
      case NavigatorField.ConfirmSiteSpecificTrackingException:
        navigatorField = "confirmSiteSpecificTrackingException";
        break;
      case NavigatorField.ConfirmWebWideTrackingException:
        navigatorField = "confirmWebWideTrackingException";
        break;
      case NavigatorField.RemoveSiteSpecificTrackingException:
        navigatorField = "removeSiteSpecificTrackingException";
        break;
      case NavigatorField.RemoveWebWideTrackingException:
        navigatorField = "removeWebWideTrackingException";
        break;
      case NavigatorField.StoreSiteSpecificTrackingException:
        navigatorField = "storeSiteSpecificTrackingException";
        break;
      case NavigatorField.StoreWebWideTrackingException:
        navigatorField = "storeWebWideTrackingException";
        break;
      case NavigatorField.WebkitPersistentStorage:
        navigatorField = "webkitPersistentStorage";
        break;
      case NavigatorField.WebkitTemporaryStorage:
        navigatorField = "webkitTemporaryStorage";
        break;
      case NavigatorField.GetStorageUpdates:
        navigatorField = "getStorageUpdates";
        break;
      case NavigatorField.WebkitGetGamepads:
        navigatorField = "webkitGetGamepads";
        break;
      case NavigatorField.WebkitGetUserMedia:
        navigatorField = "webkitGetUserMedia";
        break;
      case NavigatorField.Webdriver:
        navigatorField = "webdriver";
        break;
      case NavigatorField.Languages:
        navigatorField = "languages";
        break;
      case NavigatorField.HardwareConcurrency:
        navigatorField = "hardwareConcurrency";
        break;
      case NavigatorField.MozId:
        navigatorField = "mozId";
        break;
      case NavigatorField.MozAlarms:
        navigatorField = "mozAlarms";
        break;
      case NavigatorField.MozContacts:
        navigatorField = "mozContacts";
        break;
      case NavigatorField.MozPhoneNumberService:
        navigatorField = "mozPhoneNumberService";
        break;
      case NavigatorField.MozApps:
        navigatorField = "mozApps";
        break;
      case NavigatorField.MozTCPSocket:
        navigatorField = "mozTCPSocket";
        break;
      case NavigatorField.MozPay:
        navigatorField = "mozPay";
        break;
      case NavigatorField.GetBattery:
        navigatorField = "getBattery";
        break;
      case NavigatorField.SendBeacon:
        navigatorField = "sendBeacon";
        break;
      case NavigatorField.Permissions:
        navigatorField = "permissions";
        break;
      case NavigatorField.ServiceWorker:
        navigatorField = "serviceWorker";
        break;
      case NavigatorField.RequestMediaKeySystemAccess:
        navigatorField = "requestMediaKeySystemAccess";
        break;
      case NavigatorField.UnregisterProtocolHandler:
        navigatorField = "unregisterProtocolHandler";
        break;
      case NavigatorField.UnregisterContentHandler:
        navigatorField = "unregisterContentHandler";
        break;
      case NavigatorField.IsProtocolHandlerRegistered:
        navigatorField = "isProtocolHandlerRegistered";
        break;
      case NavigatorField.IsContentHandlerRegistered:
        navigatorField = "isContentHandlerRegistered";
        break;
      case NavigatorField.RequestMIDIAccess:
        navigatorField = "requestMIDIAccess";
        break;
      case NavigatorField.MediaDevices:
        navigatorField = "mediaDevices";
        break;
      case NavigatorField.Credentials:
        navigatorField = "credentials";
        break;
      case NavigatorField.Presentation:
        navigatorField = "presentation";
        break;
      case NavigatorField.MsLaunchUri:
        navigatorField = "msLaunchUri";
        break;
      case NavigatorField.Connection:
        navigatorField = "connection";
        break;
      case NavigatorField.GetUserMedia:
        navigatorField = "getUserMedia";
        break;
      case NavigatorField.DeviceMemory:
        navigatorField = "deviceMemory";
        break;
    }
    return navigatorField;
  }
}
