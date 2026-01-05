// Decompiled with JetBrains decompiler
// Type: Global.ZennoExtensions.ControlExtensions
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using NLog;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

#nullable disable
namespace Global.ZennoExtensions;

public static class ControlExtensions
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  private static bool _startWaitingMainForm;
  private static bool _finishWaitingMainForm;
  private static readonly object _startWaitingMainFormSync = new object();
  private static readonly object _waitMainFormQueueSync = new object();
  private static readonly Queue<Action> _waitMainFormQueue = new Queue<Action>();
  private static System.Threading.Timer _waitingMainFormTimer;
  private const int WM_SETREDRAW = 11;

  public static bool IsDesignMode => false;

  private static Task Delay(Control control)
  {
    TaskCompletionSource<object> tcs = new TaskCompletionSource<object>();
    ControlExtensions._waitingMainFormTimer = new System.Threading.Timer((TimerCallback) (o =>
    {
      if (!control.IsHandleCreated)
        return;
      tcs.TrySetResult((object) null);
      ControlExtensions._waitingMainFormTimer?.Change(-1, -1);
      ControlExtensions._waitingMainFormTimer = (System.Threading.Timer) null;
    }));
    ControlExtensions._waitingMainFormTimer.Change(0, 20);
    return (Task) tcs.Task;
  }

  private static void WaitMainForm(Action action, string stack)
  {
    lock (ControlExtensions._waitMainFormQueueSync)
      ControlExtensions._waitMainFormQueue.Enqueue((Action) (() => ControlExtensions.WaitMainFormInvoke(action, stack)));
    if (UIVariables.MainForm != null && UIVariables.MainForm.IsHandleCreated)
      ControlExtensions.InvokeActionBefore();
    lock (ControlExtensions._startWaitingMainFormSync)
    {
      if (UIVariables.MainForm == null || ControlExtensions._startWaitingMainForm)
        return;
      ControlExtensions._startWaitingMainForm = true;
      ControlExtensions.Delay((Control) UIVariables.MainForm).ContinueWith((Action<Task>) (t => ControlExtensions.InvokeActionBefore()));
    }
  }

  private static void InvokeActionBefore()
  {
    if (Thread.CurrentThread.ManagedThreadId == UIVariables.UiThreadId)
      ControlExtensions.InvokeActionBeforeUiThread();
    else
      UIVariables.MainForm?.Invoke((Delegate) (() => ControlExtensions.InvokeActionBeforeUiThread()));
  }

  private static void InvokeActionBeforeUiThread()
  {
    lock (ControlExtensions._waitMainFormQueueSync)
    {
      if (ControlExtensions._finishWaitingMainForm)
        return;
      try
      {
        while (ControlExtensions._waitMainFormQueue.Count != 0)
          ControlExtensions._waitMainFormQueue.Dequeue()();
      }
      catch (Exception ex)
      {
        ControlExtensions._log.Debug(ex, "Error in InvokeActionBefore");
      }
      finally
      {
        ControlExtensions._finishWaitingMainForm = true;
      }
    }
  }

  private static void WaitMainFormInvoke(Action action, string stack)
  {
    try
    {
      action();
    }
    catch (Exception ex)
    {
      ControlExtensions._log.Debug(ex, $"Invoke after waiting handle fail!{Environment.NewLine}{stack}");
    }
  }

  public static async Task InvokeSelfAsync(this Control control, Func<Task> action)
  {
    if (Thread.CurrentThread.ManagedThreadId == UIVariables.UiThreadId)
      await action();
    else if (UIVariables.MainForm != null && !UIVariables.MainForm.IsDisposed)
      await ControlExtensions.InvokeMainFormAsync(action);
    else if (control == null)
      ControlExtensions._log.Debug($"InvokeSelfAsync control is null!{Environment.NewLine}{Environment.StackTrace}");
    else if (!control.IsHandleCreated)
    {
      string stackTrace = Environment.StackTrace;
      ControlExtensions._log.Debug($"InvokeSelfAsync control has not handle!{Environment.NewLine}{stackTrace}");
      Task task = await Task.Run((Func<Task>) (async () =>
      {
        while (!UIVariables.MainForm.IsHandleCreated)
          await Task.Delay(20);
      })).ContinueWith<Task>((Func<Task, Task>) (async t =>
      {
        Task task1 = (Task) null;
        UIVariables.MainForm.Invoke((Delegate) (() => task1 = action()));
        if (task1 == null)
          return;
        await task1;
      }));
    }
    else
    {
      Task task = (Task) null;
      control.Invoke((Delegate) (() => task = action()));
      if (task == null)
        return;
      await task;
    }
  }

  public static async Task InvokeMainFormAsync(Func<Task> action)
  {
    if (Thread.CurrentThread.ManagedThreadId == UIVariables.UiThreadId)
      await action();
    else if (UIVariables.MainForm == null)
      ControlExtensions._log.Debug($"InvokeMainFormAsync MainForm is null!{Environment.NewLine}{Environment.StackTrace}");
    else if (!UIVariables.MainForm.IsHandleCreated)
    {
      string stackTrace = Environment.StackTrace;
      ControlExtensions._log.Debug($"InvokeMainFormAsync MainForm has not handle!{Environment.NewLine}{stackTrace}");
      Task task = await Task.Run((Func<Task>) (async () =>
      {
        while (!UIVariables.MainForm.IsHandleCreated)
          await Task.Delay(20);
      })).ContinueWith<Task>((Func<Task, Task>) (async t =>
      {
        Task task1 = (Task) null;
        UIVariables.MainForm.Invoke((Delegate) (() => task1 = action()));
        if (task1 == null)
          return;
        await task1;
      }));
    }
    else
    {
      if (!ControlExtensions._finishWaitingMainForm)
        ControlExtensions.InvokeActionBefore();
      Task task = (Task) null;
      UIVariables.MainForm.Invoke((Delegate) (() => task = action()));
      if (task == null)
        return;
      await task;
    }
  }

  public static bool IsMainFormReady
  {
    get
    {
      Form mainForm = UIVariables.MainForm;
      return mainForm != null && mainForm.IsHandleCreated;
    }
  }

  public static void InvokeMainForm(Action action)
  {
    if (Thread.CurrentThread.ManagedThreadId == UIVariables.UiThreadId)
      action();
    else if (UIVariables.MainForm == null)
      ControlExtensions._log.Debug($"InvokeSelf MainForm is null!{Environment.NewLine}{Environment.StackTrace}");
    else if (!UIVariables.MainForm.IsHandleCreated)
    {
      string stackTrace = Environment.StackTrace;
      ControlExtensions._log.Trace($"InvokeSelf MainForm has not handle!{Environment.NewLine}{stackTrace}");
      if (Variables.IsClosePending)
        throw new InvalidOperationException("InvokeSelf MainForm has not handle!");
      ControlExtensions.WaitMainForm(action, stackTrace);
    }
    else
    {
      if (!ControlExtensions._finishWaitingMainForm)
        ControlExtensions.InvokeActionBefore();
      try
      {
        UIVariables.MainForm.Invoke((Delegate) action);
      }
      catch (ObjectDisposedException ex)
      {
        ControlExtensions._log.Debug((Exception) ex, "InvokeMainForm main form is already disposed");
      }
    }
  }

  public static void InvokeSelf(this Control control, Action action)
  {
    if (Thread.CurrentThread.ManagedThreadId == UIVariables.UiThreadId)
      action();
    else if (UIVariables.MainForm != null && !UIVariables.MainForm.IsDisposed)
      ControlExtensions.InvokeMainForm(action);
    else if (control == null)
      ControlExtensions._log.Debug($"InvokeSelf control is null!{Environment.NewLine}{Environment.StackTrace}");
    else if (!control.IsHandleCreated)
    {
      string stackTrace = Environment.StackTrace;
      ControlExtensions._log.Debug($"InvokeSelf control has not handle! MainForm is null!{Environment.NewLine}{stackTrace}");
      if (Variables.IsClosePending)
        throw new InvalidOperationException("InvokeSelf control has not handle! MainForm is null!");
      ControlExtensions.WaitMainForm(action, stackTrace);
    }
    else
      control.Invoke((Delegate) action);
  }

  public static T InvokeMainForm<T>(Func<T> action)
  {
    if (Thread.CurrentThread.ManagedThreadId == UIVariables.UiThreadId)
      return action();
    if (UIVariables.MainForm == null)
    {
      string stackTrace = Environment.StackTrace;
      ControlExtensions._log.Debug($"InvokeMainForm MainForm is null!{Environment.NewLine}{stackTrace}");
      return default (T);
    }
    if (!UIVariables.MainForm.IsHandleCreated)
    {
      string stackTrace = Environment.StackTrace;
      ControlExtensions._log.Debug($"InvokeMainForm MainForm has not handle!{Environment.NewLine}{stackTrace}");
      return default (T);
    }
    if (UIVariables.MainForm.IsDisposed)
    {
      string stackTrace = Environment.StackTrace;
      ControlExtensions._log.Debug($"InvokeMainForm MainForm is disposed!{Environment.NewLine}{stackTrace}");
      return default (T);
    }
    if (!ControlExtensions._finishWaitingMainForm)
      ControlExtensions.InvokeActionBefore();
    T res = default (T);
    UIVariables.MainForm.Invoke((Delegate) (() => res = action()));
    return res;
  }

  public static T InvokeSelf<T>(this Control control, Func<T> action)
  {
    if (Thread.CurrentThread.ManagedThreadId == UIVariables.UiThreadId)
      return action();
    if (UIVariables.MainForm != null && UIVariables.MainForm.IsHandleCreated && !UIVariables.MainForm.IsDisposed)
      return ControlExtensions.InvokeMainForm<T>(action);
    if (control == null)
    {
      string stackTrace = Environment.StackTrace;
      ControlExtensions._log.Debug($"InvokeSelf control is null!{Environment.NewLine}{stackTrace}");
      return default (T);
    }
    if (!control.IsHandleCreated)
    {
      string stackTrace = Environment.StackTrace;
      ControlExtensions._log.Debug($"InvokeSelf control has not handle!{Environment.NewLine}{stackTrace}");
      return default (T);
    }
    if (control.IsDisposed)
    {
      string stackTrace = Environment.StackTrace;
      ControlExtensions._log.Debug($"InvokeSelf control is disposed!{Environment.NewLine}{stackTrace}");
      return default (T);
    }
    T res = default (T);
    control.Invoke((Delegate) (() => res = action()));
    return res;
  }

  public static void BeginInvokeMainFrom(Action action)
  {
    if (UIVariables.MainForm == null)
    {
      string stackTrace = Environment.StackTrace;
      ControlExtensions._log.Debug($"InvokeMainForm MainForm is null!{Environment.NewLine}{stackTrace}");
    }
    else if (!UIVariables.MainForm.IsHandleCreated)
    {
      string stackTrace = Environment.StackTrace;
      ControlExtensions._log.Debug($"InvokeMainForm MainForm has not handle!{Environment.NewLine}{stackTrace}");
    }
    else if (UIVariables.MainForm.IsDisposed)
    {
      string stackTrace = Environment.StackTrace;
      ControlExtensions._log.Debug($"InvokeMainForm MainForm is disposed!{Environment.NewLine}{stackTrace}");
    }
    else
      UIVariables.MainForm.BeginInvoke((Delegate) action);
  }

  public static void BeginInvokeSelf(this Control control, Action action)
  {
    if (UIVariables.MainForm != null && UIVariables.MainForm.IsHandleCreated && !UIVariables.MainForm.IsDisposed)
      ControlExtensions.BeginInvokeMainFrom(action);
    else if (control == null)
    {
      string stackTrace = Environment.StackTrace;
      ControlExtensions._log.Debug($"BeginInvokeSelf control is null!{Environment.NewLine}{stackTrace}");
    }
    else if (!control.IsHandleCreated)
    {
      string stackTrace = Environment.StackTrace;
      ControlExtensions._log.Debug($"BeginInvokeSelf control has not handle!{Environment.NewLine}{stackTrace}");
    }
    else if (control.IsDisposed)
    {
      string stackTrace = Environment.StackTrace;
      ControlExtensions._log.Debug($"BeginInvokeSelf control is disposed!{Environment.NewLine}{stackTrace}");
    }
    else
      control.BeginInvoke((Delegate) action);
  }

  public static void SetControlOptions(this Control control)
  {
    try
    {
      if (ControlExtensions.IsDesignMode)
        return;
      bool flag = GlobalSettings.Settings.ReadSetting<bool>("ProjectMaker", "ProjectEditor", "UseAutoComplete", (object) true);
      foreach (ComboBoxEdit comboBoxEdit in control.Controls.OfType<ComboBoxEdit>())
      {
        if (comboBoxEdit.Properties.AutoComplete)
          comboBoxEdit.Properties.AutoComplete = flag;
      }
      foreach (Control control1 in control.Controls.OfType<Control>())
      {
        if (control1.Controls.Count > 0)
          control1.SetControlOptions();
      }
    }
    catch (Exception ex)
    {
      ControlExtensions._log.Debug(ex, "SetControlOptions problem");
    }
  }

  public static bool IsOnScreen(this Form form)
  {
    try
    {
      foreach (Screen allScreen in Screen.AllScreens)
      {
        if (allScreen.WorkingArea.Contains(new Rectangle(form.Left, form.Top, form.Width, form.Height)))
          return true;
      }
      return false;
    }
    catch
    {
      return false;
    }
  }

  [DllImport("user32.dll")]
  private static extern int SendMessage(IntPtr hWnd, int wMsg, bool wParam, int lParam);

  public static void SuspendDrawing(this Control control)
  {
    control.InvokeSelf((Action) (() => ControlExtensions.SendMessage(control.Handle, 11, false, 0)));
  }

  public static void ResumeDrawing(this Control control)
  {
    control.InvokeSelf((Action) (() =>
    {
      ControlExtensions.SendMessage(control.Handle, 11, true, 0);
      control.Invalidate(true);
      control.Update();
    }));
  }

  public static void Sort(this ImageComboBoxItemCollection collection)
  {
    ImageComboBoxItem[] array = collection.ToArray<ImageComboBoxItem>();
    Array.Sort<ImageComboBoxItem>(array, (Comparison<ImageComboBoxItem>) ((a, b) => a.Description.CompareTo(b.Description)));
    collection.Clear();
    collection.AddRange(array);
  }

  public static void AddEnumExclude(
    this ImageComboBoxItemCollection collection,
    Type enumType,
    params Enum[] membersToExclude)
  {
    collection.AddEnum(enumType);
    foreach (Enum val in membersToExclude)
      collection.Remove((object) collection.GetItem((object) val));
  }

  public static void AddEnumExclude<TEnum>(
    this ImageComboBoxItemCollection collection,
    Func<TEnum, string> enumTypeToStringConverter,
    params TEnum[] membersToExclude)
    where TEnum : Enum
  {
    collection.AddEnum<TEnum>((Converter<TEnum, string>) (enumType => enumTypeToStringConverter(enumType)));
    foreach (TEnum val in membersToExclude)
      collection.Remove((object) collection.GetItem((object) val));
  }
}
