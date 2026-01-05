// Decompiled with JetBrains decompiler
// Type: Global.Variables
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.Config;
using Global.Properties;
using Global.SettingsManager.Gecko;
using Global.SpecialClass;
using Microsoft.Win32;
using NLog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using ZennoLab.InterfacesLibrary.Enums.Browser;

#nullable disable
namespace Global;

public static class Variables
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  public static MyRandom MainRandom = new MyRandom();
  public static List<string> UsedFiles = new List<string>();
  private static readonly string _startupPath;
  private static volatile bool _isDebugMode;
  public static volatile bool IsZennoPosterPaused;
  public static volatile bool IsZennoPosterHaveWork;
  public static volatile bool IsGlobalRunDebugMode;
  public static volatile bool IsDebugInfoMode;
  public static volatile bool IsEnvironmentVisible;
  public static volatile bool IsTestSystem;
  public static volatile bool IsCodeCreator;
  public static volatile bool IsProjectMaker;
  public static volatile bool IsSocial;
  public static volatile bool IsZennoBox;
  public static volatile bool IsZennoBoxSpecial;
  public static volatile bool IsZennoDroid;
  public static volatile bool IsCapMonster;
  public static volatile bool IsProxyChecker;
  public static volatile bool IsCodeRunner;
  public static volatile bool IsWaitEmailConfirmation;
  public static bool IsDemoProjectDebugger;
  public static bool IsZennoPosterMainFormShown;
  public static bool IsBenchmark;
  public static bool AllowGuide;
  private static BrowserType _instanceBrowserType;
  private static volatile bool _isMultiBrowser;
  public static ZennoDefaultSettingsBase ZennoDefaultSettings;
  public static readonly SortedList<BrowserType, bool> MultiBrowserMap;
  public static readonly SortedList<BrowserType, string> SuffixBrowserMap;
  public static volatile bool IsAdminMessageShown;
  public static volatile bool IsClosePending;
  public static volatile bool IsPauseTasks;
  public static volatile bool UseDoEvents;
  public static volatile bool UseRaiseIdle;
  public static volatile int ChromeLoaded;
  public static volatile bool XpcomDoEvents;
  public static AutoResetEvent DebugWaiter;
  public static int ZennoPosterPort;
  public static int ProjectMakerInstancePort;
  public static int DebugInstancePort;
  public static int DebugInstanceTcpPort;
  public static List<string> ReCaptcha2Modules;
  public static List<string> HCaptchaModules;
  public static List<string> TranslateService;
  public static string UpdatesInfo;
  public static volatile bool IsControlKeyPressed;
  public static volatile bool IsSpaceKeyPressed;
  public static string[] VersionsArray;

  public static string StartupPath => Variables._startupPath;

  public static string FileLocation(string fileName)
  {
    fileName = fileName.TrimStart(' ');
    if (fileName.StartsWith("\\\\") || fileName.Length > 2 && fileName[1] == ':')
      return fileName;
    fileName = fileName.TrimStart('\\', '/');
    return !fileName.ToLower().EndsWith("capmonster") ? $"{Variables.StartupPath}\\{fileName}" : $"{Variables.StartupPath}\\Modules\\CaptchaRecognition\\{fileName}";
  }

  public static object StoredProjects { get; set; }

  public static event EventHandler<bool> DebugModeChanged;

  private static void OnDebugModeChanged(bool value)
  {
    EventHandler<bool> debugModeChanged = Variables.DebugModeChanged;
    if (debugModeChanged == null)
      return;
    debugModeChanged((object) null, value);
  }

  public static bool IsDebugMode
  {
    get => Variables._isDebugMode;
    set
    {
      if (Variables._isDebugMode == value)
        return;
      Variables._isDebugMode = value;
      Variables.OnDebugModeChanged(value);
    }
  }

  public static bool IsProjectMakerNotDebug => Variables.IsProjectMaker && !Variables.IsDebugMode;

  public static event EventHandler BrowserTypeChanged;

  private static void OnBrowserTypeChanged()
  {
    EventHandler browserTypeChanged = Variables.BrowserTypeChanged;
    if (browserTypeChanged == null)
      return;
    browserTypeChanged((object) null, EventArgs.Empty);
  }

  public static BrowserType InstanceBrowserType
  {
    get => Variables._instanceBrowserType;
    set
    {
      Variables._instanceBrowserType = value;
      Variables._isMultiBrowser = Variables.MultiBrowserMap[value];
      switch (value)
      {
        case BrowserType.WithoutBrowser:
        case BrowserType.Firefox45:
          Variables.ZennoDefaultSettings = (ZennoDefaultSettingsBase) new ZennoDefaultSettingsFirefox45();
          break;
        case BrowserType.Firefox52:
        case BrowserType.Firefox52x64:
          Variables.ZennoDefaultSettings = (ZennoDefaultSettingsBase) new ZennoDefaultSettingsFirefox52();
          break;
        case BrowserType.Chrome:
        case BrowserType.Chromium:
        case BrowserType.ChromiumFromZB:
          Variables.ZennoDefaultSettings = (ZennoDefaultSettingsBase) new ZennoDefaultSettingsChrome();
          break;
      }
      Variables.OnBrowserTypeChanged();
    }
  }

  public static string InstanceBrowserArgs { get; set; }

  public static string InstanceSpecialArgs { get; set; }

  public static bool IsMultiBrowser => Variables._isMultiBrowser;

  public static BrowserType DefaultBrowser => BrowserType.Chromium;

  public static bool ValidateBrowserType(BrowserType type)
  {
    return Environment.Is64BitOperatingSystem || type != BrowserType.Firefox52x64;
  }

  public static string CurrentScriptAddressHttp { get; set; }

  public static string CurrentScriptAddressHttps { get; set; }

  public static event EventHandler OnSetupValueFromMacrossBuilder;

  public static void SetupValueFromMacrossBuilder(string value)
  {
    EventHandler fromMacrossBuilder = Variables.OnSetupValueFromMacrossBuilder;
    if (fromMacrossBuilder == null)
      return;
    fromMacrossBuilder((object) value, (EventArgs) null);
  }

  public static bool IsOnSetupValueFromMacrossBuilderSuscribed
  {
    get => Variables.OnSetupValueFromMacrossBuilder != null;
  }

  public static string HddGuid => Resources.hddguid;

  public static object LocalMessageService { get; set; }

  public static string GetProductState()
  {
    string productState = "ZennoPoster";
    if (Variables.IsProjectMaker)
      productState = "ProjectMaker";
    if (Variables.IsCodeCreator)
      productState = "CodeCreator";
    if (Variables.IsSocial)
      productState = "Z-Social";
    if (Variables.IsZennoBox)
      productState = "ZennoBox";
    if (Variables.IsZennoBoxSpecial)
      productState = "ZennoBox Special";
    if (Variables.IsZennoDroid)
      productState = !Variables.IsProjectMaker ? "ZennoDroid" : "ProjectMaker for ZennoDroid";
    if (Variables.IsCapMonster)
      productState = "CapMonster";
    if (Variables.IsProxyChecker)
      productState = "ProxyChecker";
    return productState;
  }

  public static string FileExtension => !Variables.IsZennoDroid ? "zp" : "droid";

  public static string OldFileExtension => "xmlz";

  public static string PluginFileExtension => "zpg";

  public static bool IsServerOS
  {
    get
    {
      try
      {
        using (RegistryKey registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Control\\ProductOptions"))
        {
          if (registryKey != null)
            return registryKey.GetValue("ProductType").ToString() == "ServerNT";
        }
      }
      catch (Exception ex)
      {
        return false;
      }
      return false;
    }
  }

  public static string Locale
  {
    get
    {
      string productLocale = CommonConfig.Instance.ProductLocale;
      return productLocale == "RU" || productLocale == "EN" || productLocale == "CN" ? productLocale : "EN";
    }
  }

  static Variables()
  {
    Assembly assembly = Assembly.GetEntryAssembly();
    if ((object) assembly == null)
      assembly = Assembly.GetExecutingAssembly();
    Variables._startupPath = Path.GetDirectoryName(new Uri(assembly.CodeBase).LocalPath);
    Variables._isDebugMode = false;
    Variables.IsZennoPosterPaused = false;
    Variables.IsGlobalRunDebugMode = false;
    Variables.IsDebugInfoMode = false;
    Variables.IsEnvironmentVisible = false;
    Variables.IsTestSystem = false;
    Variables.IsCodeCreator = false;
    Variables.IsProjectMaker = false;
    Variables.IsSocial = false;
    Variables.IsZennoBox = false;
    Variables.IsZennoBoxSpecial = false;
    Variables.IsZennoDroid = false;
    Variables.IsCapMonster = false;
    Variables.IsProxyChecker = false;
    Variables.IsCodeRunner = false;
    Variables.IsWaitEmailConfirmation = true;
    Variables.IsDemoProjectDebugger = false;
    Variables.IsZennoPosterMainFormShown = false;
    Variables.IsBenchmark = false;
    Variables.AllowGuide = true;
    Variables.ZennoDefaultSettings = (ZennoDefaultSettingsBase) new ZennoDefaultSettingsFirefox45();
    Variables.MultiBrowserMap = new SortedList<BrowserType, bool>()
    {
      {
        BrowserType.WithoutBrowser,
        true
      },
      {
        BrowserType.Firefox45,
        true
      },
      {
        BrowserType.Firefox52,
        false
      },
      {
        BrowserType.Firefox52x64,
        false
      },
      {
        BrowserType.Chrome,
        false
      },
      {
        BrowserType.Chromium,
        false
      },
      {
        BrowserType.ChromiumFromZB,
        false
      }
    };
    Variables.SuffixBrowserMap = new SortedList<BrowserType, string>()
    {
      {
        BrowserType.Firefox45,
        "_ff45"
      },
      {
        BrowserType.Firefox52,
        "_ff52"
      },
      {
        BrowserType.Firefox52x64,
        "_x64_ff52"
      },
      {
        BrowserType.Chrome,
        "_cr"
      },
      {
        BrowserType.Chromium,
        "_cr"
      }
    };
    Variables.IsAdminMessageShown = false;
    Variables.IsClosePending = false;
    Variables.IsPauseTasks = false;
    Variables.UseDoEvents = true;
    Variables.UseRaiseIdle = false;
    Variables.ChromeLoaded = 0;
    Variables.XpcomDoEvents = false;
    Variables.DebugWaiter = new AutoResetEvent(true);
    Variables.ZennoPosterPort = 50550;
    Variables.ProjectMakerInstancePort = 40500;
    Variables.DebugInstancePort = 50606;
    Variables.DebugInstanceTcpPort = 5066;
    Variables.ReCaptcha2Modules = new List<string>((IEnumerable<string>) new string[7]
    {
      "CapMonsterCloud.dll",
      "Anti-Captcha.dll",
      "CapMonster2.dll",
      "ImageTyperzCaptchaModule.dll",
      "RuCaptcha.dll",
      "DeathByCaptcha.dll",
      "_2Captcha.dll"
    });
    Variables.HCaptchaModules = new List<string>((IEnumerable<string>) new string[4]
    {
      "CapMonsterCloud.dll",
      "Anti-Captcha.dll",
      "RuCaptcha.dll",
      "_2Captcha.dll"
    });
    Variables.TranslateService = new List<string>((IEnumerable<string>) new string[6]
    {
      "BaiduTranslate.dll",
      "GoogleTranslateViaWebInterface.dll",
      "GoogleTranslate.dll",
      "YandexTranslate.dll",
      "MicrosoftTranslate.dll",
      "DeeplTranslate.dll"
    });
    Variables.IsControlKeyPressed = false;
    Variables.IsSpaceKeyPressed = false;
    Variables.VersionsArray = new string[54]
    {
      "7.8.9.0",
      "7.8.8.0",
      "7.8.7.0",
      "7.8.6.0",
      "7.8.5.0",
      "7.8.4.1",
      "7.8.4.0",
      "7.8.3.0",
      "7.8.2.0",
      "7.8.1.0",
      "7.8.0.0",
      "7.7.21.0",
      "7.7.20.0",
      "7.7.19.0",
      "7.7.18.1",
      "7.7.18.0",
      "7.7.17.0",
      "7.7.16.0",
      "7.7.15.0",
      "7.7.14.0",
      "7.7.13.0",
      "7.7.12.0",
      "7.7.11.0",
      "7.7.10.0",
      "7.7.9.0",
      "7.7.8.0",
      "7.7.7.0",
      "7.7.6.0",
      "7.7.5.0",
      "7.7.4.0",
      "7.7.3.0",
      "7.7.2.0",
      "7.7.1.0",
      "7.7.0.0",
      "7.6.1.0",
      "7.6.0.0",
      "7.5.1.0",
      "7.5.0.0",
      "7.4.0.0",
      "7.3.2.1",
      "7.3.2.0",
      "7.3.1.1",
      "7.3.1.0",
      "7.3.0.0",
      "7.2.1.1",
      "7.2.1.0",
      "7.2.0.0",
      "7.1.7.1",
      "7.1.7.0",
      "7.1.6.1",
      "7.1.6.0",
      "7.1.5.0",
      "7.1.4.0",
      "7.1.3.0"
    };
  }
}
