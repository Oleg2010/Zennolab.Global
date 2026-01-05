// Decompiled with JetBrains decompiler
// Type: Global.SpecialForms.AsyncSplash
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

public class AsyncSplash : IDisposable
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  private SplashForm _splashForm;
  private readonly object _syncObj = new object();
  private volatile bool _isInitilized;

  public AsyncSplash(string text, bool centerScreen = true, Point position = default (Point))
  {
    AsyncSplash asyncSplash = this;
    if (Variables.IsTestSystem)
      return;
    Thread thread = new Thread((ThreadStart) (() =>
    {
      try
      {
        AsyncSplash asyncSplash1 = asyncSplash;
        asyncSplash1._splashForm = new SplashForm()
        {
          Message = text,
          Location = position,
          StartPosition = centerScreen ? FormStartPosition.CenterScreen : FormStartPosition.Manual
        };
        if (centerScreen)
        {
          try
          {
            Rectangle workingArea = Screen.FromControl((Control) asyncSplash._splashForm).WorkingArea;
            asyncSplash._splashForm.Location = new Point()
            {
              X = Math.Max(workingArea.X, workingArea.X + (workingArea.Width - asyncSplash._splashForm.Width) / 2),
              Y = Math.Max(workingArea.Y, workingArea.Y + (workingArea.Height - asyncSplash._splashForm.Height) / 2)
            };
          }
          catch (Exception ex)
          {
            AsyncSplash._log.Debug(ex, "AsyncSplash unable to calculate location");
          }
        }
        asyncSplash._isInitilized = true;
        UIVariables.SplashForm = asyncSplash;
        Application.Run((Form) asyncSplash._splashForm);
      }
      catch (Exception ex)
      {
        AsyncSplash._log.Debug(ex, "AsyncSplash unable to run");
      }
      finally
      {
        asyncSplash._isInitilized = true;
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
        this._splashForm = (SplashForm) null;
        UIVariables.SplashForm = (AsyncSplash) null;
      }
      catch (Exception ex)
      {
        AsyncSplash._log.Debug(ex, "AsyncSplash unable to close");
      }
    }
  }
}
