// Decompiled with JetBrains decompiler
// Type: Global.SpecialForms.Splash
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using NLog;
using System;
using System.Drawing;
using System.Windows.Forms;

#nullable disable
namespace Global.SpecialForms;

public class Splash : IDisposable
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  private static readonly Lazy<SplashForm> _splashForm = new Lazy<SplashForm>((Func<SplashForm>) (() => new SplashForm()));
  private static readonly Lazy<SplashForm> _loadingForm = new Lazy<SplashForm>((Func<SplashForm>) (() => new SplashForm()));

  public static SplashForm SplashForm => Splash._splashForm.Value;

  public static SplashForm LoadingForm => Splash._loadingForm.Value;

  public Splash(string text, bool centerScreen = true, Point position = default (Point))
  {
    if (Variables.IsTestSystem)
      return;
    Splash.LoadingForm.Hide();
    Splash.SplashForm.Message = text;
    Splash.SplashForm.Location = position;
    Splash.SplashForm.StartPosition = centerScreen ? FormStartPosition.CenterScreen : FormStartPosition.Manual;
    if (centerScreen)
    {
      try
      {
        Rectangle workingArea = Screen.FromControl((Control) Splash.SplashForm).WorkingArea;
        Splash.SplashForm.Location = new Point()
        {
          X = Math.Max(workingArea.X, workingArea.X + (workingArea.Width - Splash.SplashForm.Width) / 2),
          Y = Math.Max(workingArea.Y, workingArea.Y + (workingArea.Height - Splash.SplashForm.Height) / 2)
        };
      }
      catch (Exception ex)
      {
        Splash._log.Debug(ex, "Unable to calculate location");
      }
    }
    Splash.SplashForm.Show();
    Application.DoEvents();
  }

  public void Dispose()
  {
    if (Variables.IsTestSystem)
      return;
    Splash.SplashForm.Hide();
  }
}
