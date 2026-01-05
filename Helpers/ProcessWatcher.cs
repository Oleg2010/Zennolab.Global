// Decompiled with JetBrains decompiler
// Type: Global.Helpers.ProcessWatcher
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.Args;
using NLog;
using System;
using System.Management;

#nullable disable
namespace Global.Helpers;

public class ProcessWatcher
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();

  public ProcessWatcher()
  {
    ManagementEventWatcher managementEventWatcher1 = new ManagementEventWatcher((EventQuery) new WqlEventQuery("SELECT * FROM Win32_ProcessStartTrace"));
    managementEventWatcher1.EventArrived += new EventArrivedEventHandler(this.StartWatchEventArrived);
    managementEventWatcher1.Start();
    ManagementEventWatcher managementEventWatcher2 = new ManagementEventWatcher((EventQuery) new WqlEventQuery("SELECT * FROM Win32_ProcessStopTrace"));
    managementEventWatcher2.EventArrived += new EventArrivedEventHandler(this.StopWatchEventArrived);
    managementEventWatcher2.Start();
  }

  public event EventHandler<ProcessWatcherEventArgs> ProcessStarted;

  public event EventHandler<ProcessWatcherEventArgs> ProcessStopped;

  protected virtual void OnProcessStarted(ProcessWatcherEventArgs e)
  {
    EventHandler<ProcessWatcherEventArgs> processStarted = this.ProcessStarted;
    if (processStarted == null)
      return;
    processStarted((object) this, e);
  }

  protected virtual void OnProcessStopped(ProcessWatcherEventArgs e)
  {
    EventHandler<ProcessWatcherEventArgs> processStopped = this.ProcessStopped;
    if (processStopped == null)
      return;
    processStopped((object) this, e);
  }

  protected void StartWatchEventArrived(object sender, EventArrivedEventArgs e)
  {
    try
    {
      this.OnProcessStarted(new ProcessWatcherEventArgs(Convert.ToInt32(e.NewEvent.Properties["ProcessID"].Value), Convert.ToInt32(e.NewEvent.Properties["ParentProcessID"].Value), Convert.ToString(e.NewEvent.Properties["ProcessName"].Value)));
    }
    catch (Exception ex)
    {
      ProcessWatcher._log.Trace(ex, "Error in StartWatchEventArrived");
    }
  }

  protected void StopWatchEventArrived(object sender, EventArrivedEventArgs e)
  {
    try
    {
      this.OnProcessStopped(new ProcessWatcherEventArgs(Convert.ToInt32(e.NewEvent.Properties["ProcessID"].Value), Convert.ToInt32(e.NewEvent.Properties["ParentProcessID"].Value), Convert.ToString(e.NewEvent.Properties["ProcessName"].Value)));
    }
    catch (Exception ex)
    {
      ProcessWatcher._log.Trace(ex, "Error in StopWatchEventArrived");
    }
  }
}
