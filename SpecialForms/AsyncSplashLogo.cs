// Decompiled with JetBrains decompiler
// Type: Global.SpecialForms.AsyncSplashLogo
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using NLog;
using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;

#nullable disable
namespace Global.SpecialForms;

public class AsyncSplashLogo : IDisposable
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  private SplashLogoForm _splashForm;
  private readonly object _syncObj = new object();
  private volatile bool _isInitilized;

  public AsyncSplashLogo(string text, bool centerScreen = true, Point position = default (Point))
  {
    AsyncSplashLogo asyncSplashLogo = this;
    if (Variables.IsTestSystem)
      return;
    Thread thread = new Thread((ThreadStart) (() =>
    {
      try
      {
        AsyncSplashLogo asyncSplashLogo1 = asyncSplashLogo;
        asyncSplashLogo1._splashForm = new SplashLogoForm()
        {
          Message = text,
          Location = position,
          StartPosition = centerScreen ? FormStartPosition.CenterScreen : FormStartPosition.Manual
        };
        if (centerScreen)
        {
          try
          {
            Rectangle workingArea = Screen.FromControl((Control) asyncSplashLogo._splashForm).WorkingArea;
            asyncSplashLogo._splashForm.Location = new Point()
            {
              X = Math.Max(workingArea.X, workingArea.X + (workingArea.Width - asyncSplashLogo._splashForm.Width) / 2),
              Y = Math.Max(workingArea.Y, workingArea.Y + (workingArea.Height - asyncSplashLogo._splashForm.Height) / 2)
            };
          }
          catch (Exception ex)
          {
            AsyncSplashLogo._log.Debug(ex, "AsyncSplash unable to calculate location");
          }
        }
        asyncSplashLogo._isInitilized = true;
        Application.Run((Form) asyncSplashLogo._splashForm);
      }
      catch (Exception ex)
      {
        AsyncSplashLogo._log.Debug(ex, "AsyncSplash unable to run");
      }
      finally
      {
        asyncSplashLogo._isInitilized = true;
      }
    }));
    thread.Name = "Async Splash thread";
    thread.SetApartmentState(ApartmentState.STA);
    thread.Start();
    while (!this._isInitilized)
      Thread.Sleep(15);
  }

  public string Message
  {
    get
    {
      return this._splashForm == null || this._splashForm.IsDisposed ? string.Empty : this._splashForm.Message;
    }
    set
    {
      if (this._splashForm == null || this._splashForm.IsDisposed || !this._splashForm.IsHandleCreated)
        return;
      this._splashForm.Invoke((Delegate) (() => this._splashForm.Message = value));
    }
  }

  public void Dispose()
  {
    if (this._splashForm == null)
      return;
    lock (this._syncObj)
    {
      try
      {
        this._splashForm.Invoke((Delegate) new Action(((Form) this._splashForm).Close));
        this._splashForm.Dispose();
        this._splashForm = (SplashLogoForm) null;
      }
      catch (Exception ex)
      {
        AsyncSplashLogo._log.Debug(ex, "AsyncSplash unable to close");
      }
    }
  }
}
