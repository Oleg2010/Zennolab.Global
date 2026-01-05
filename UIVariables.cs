// Decompiled with JetBrains decompiler
// Type: Global.UIVariables
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.Properties;
using Global.SpecialForms;
using NLog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;

#nullable disable
namespace Global;

public class UIVariables
{
  public static int UiThreadId;
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  private static Form _mainForm;
  private static bool _mainFormShown;
  private static volatile bool _subscribed;
  public const string ChilkatRootFileName = "ChilkatDotNet45";

  public static event EventHandler ButtonsDataChanged;

  public static event EventHandler ResetMenuButtonsData;

  public static event EventHandler ResetHeaderButtonsData;

  public static event EventHandler<string> InitializeGoogleSheetsServices;

  public static event EventHandler ResetGoogleSpreadsheetsServices;

  public static event EventHandler RequiredSettingsScroll;

  public static void OnResetMenuButtons()
  {
    UIVariables.MenuButtons.Clear();
    EventHandler resetMenuButtonsData = UIVariables.ResetMenuButtonsData;
    if (resetMenuButtonsData == null)
      return;
    resetMenuButtonsData((object) null, (EventArgs) null);
  }

  public static void OnResetHeaderButtons()
  {
    UIVariables.HeaderButtons.Clear();
    EventHandler headerButtonsData = UIVariables.ResetHeaderButtonsData;
    if (headerButtonsData == null)
      return;
    headerButtonsData((object) null, (EventArgs) null);
  }

  public static void OnRequireSettingsScroll(object control)
  {
    EventHandler requiredSettingsScroll = UIVariables.RequiredSettingsScroll;
    if (requiredSettingsScroll == null)
      return;
    requiredSettingsScroll(control, (EventArgs) null);
  }

  public static void OnInitializeGoogleSheetsServices(string credentialsPath)
  {
    EventHandler<string> googleSheetsServices = UIVariables.InitializeGoogleSheetsServices;
    if (googleSheetsServices == null)
      return;
    googleSheetsServices((object) null, credentialsPath);
  }

  public static void OnResetGoogleSheetsServices()
  {
    EventHandler spreadsheetsServices = UIVariables.ResetGoogleSpreadsheetsServices;
    if (spreadsheetsServices == null)
      return;
    spreadsheetsServices((object) null, (EventArgs) null);
  }

  public static List<MenuItemButton> MenuButtons { get; } = new List<MenuItemButton>();

  public static List<HeaderItemButton> HeaderButtons { get; } = new List<HeaderItemButton>();

  public static List<MenuItemButtonSerialized> SeriaLizedMenuButtons
  {
    get
    {
      return UIVariables.MenuButtons.Select<MenuItemButton, MenuItemButtonSerialized>((Func<MenuItemButton, MenuItemButtonSerialized>) (el => new MenuItemButtonSerialized(el.ResourceName, el.IsVisible))).ToList<MenuItemButtonSerialized>();
    }
  }

  public static List<MenuItemButtonSerialized> SeriaLizedHeaderButtons
  {
    get
    {
      return UIVariables.HeaderButtons.Select<HeaderItemButton, MenuItemButtonSerialized>((Func<HeaderItemButton, MenuItemButtonSerialized>) (el => new MenuItemButtonSerialized(el.ResourceName, el.IsVisible))).ToList<MenuItemButtonSerialized>();
    }
  }

  public static Form MainForm
  {
    get => UIVariables._mainForm;
    set
    {
      if (UIVariables._mainForm != null)
      {
        UIVariables._mainForm.Shown -= new EventHandler(UIVariables.MainForm_Shown);
        UIVariables._mainFormShown = false;
      }
      UIVariables._mainForm = value;
      UIVariables._mainForm.Shown += new EventHandler(UIVariables.MainForm_Shown);
    }
  }

  public static bool MainFormShown => UIVariables._mainForm == null || UIVariables._mainFormShown;

  public static SynchronizationContext MainContext { get; set; }

  public static bool IsRDPOrVNC => SystemInformation.TerminalServerSession;

  public static AsyncSplash SplashForm { get; set; }

  public static void SaveMenuButtonsSettings(
    List<MenuItemButton> menuButtonsUpdate,
    List<HeaderItemButton> headerButtonsUpdate)
  {
    if (menuButtonsUpdate != null)
    {
      UIVariables.MenuButtons.Clear();
      UIVariables.MenuButtons.AddRange((IEnumerable<MenuItemButton>) menuButtonsUpdate);
    }
    if (headerButtonsUpdate != null)
    {
      UIVariables.HeaderButtons.Clear();
      UIVariables.HeaderButtons.AddRange((IEnumerable<HeaderItemButton>) headerButtonsUpdate);
    }
    EventHandler buttonsDataChanged = UIVariables.ButtonsDataChanged;
    if (buttonsDataChanged == null)
      return;
    buttonsDataChanged((object) null, (EventArgs) null);
  }

  public static void SubscribeAssemblyResolve()
  {
    if (UIVariables._subscribed)
      return;
    AppDomain.CurrentDomain.AssemblyResolve += new ResolveEventHandler(UIVariables.CurrentDomain_AssemblyResolve);
    UIVariables._subscribed = true;
  }

  public static Assembly CurrentDomain_AssemblyResolve(object sender, ResolveEventArgs args)
  {
    if (args.Name.StartsWith("ChilkatDotNet45", StringComparison.InvariantCultureIgnoreCase))
    {
      try
      {
        Assembly assembly = Assembly.GetEntryAssembly();
        if ((object) assembly == null)
          assembly = Assembly.GetExecutingAssembly();
        return Assembly.LoadFrom(Path.Combine(Path.GetDirectoryName(new Uri(assembly.CodeBase).LocalPath) ?? throw new Exception("Unable to locate Chilkat library"), "ChilkatDotNet45" + $"-{(!Environment.Is64BitProcess ? (object) "32" : (object) "64")}.dll"));
      }
      catch (Exception ex)
      {
        UIVariables._log.Error(ex, "Error in loading Chilkat dll");
        string str = Environment.Is64BitProcess ? "x64" : "x86";
        StringBuilder stringBuilder = new StringBuilder();
        stringBuilder.AppendLine(string.Format(ZennoLab_GlobalStringResources.произошла_ошибка_загрузки_пакета_, (object) str));
        stringBuilder.AppendLine(ZennoLab_GlobalStringResources.пожалуйста_переустановите_данный_);
        int num = (int) MessageBoxLoader.ShowXtraMessageBox(stringBuilder.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
      }
      return (Assembly) null;
    }
    if (args.Name.StartsWith("mscorlib.XmlSerializers", StringComparison.InvariantCultureIgnoreCase))
    {
      try
      {
        return Assembly.Load("System.Xml, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089");
      }
      catch
      {
        return (Assembly) null;
      }
    }
    else
    {
      Match match = Regex.Match(args.Name, "(ZennoLab\\.[a-zA-Z]+)\\.XmlSerializers(, Version=.*)");
      if (!match.Success)
        return (Assembly) null;
      try
      {
        return Assembly.Load(match.Groups[1].Value + match.Groups[2].Value);
      }
      catch
      {
        return (Assembly) null;
      }
    }
  }

  private static void MainForm_Shown(object sender, EventArgs e)
  {
    UIVariables._mainFormShown = true;
    UIVariables._mainForm.Shown -= new EventHandler(UIVariables.MainForm_Shown);
  }
}
