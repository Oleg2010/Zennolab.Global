// Decompiled with JetBrains decompiler
// Type: Global.Utilities.DoNotRaiseEventsTooOftenAssistant
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Threading;

#nullable disable
namespace Global.Utilities;

public class DoNotRaiseEventsTooOftenAssistant
{
  private Timer _waitingTimer;

  public event EventHandler Idled = (_param1, _param2) => { };

  public int WaitingMilliSeconds { get; set; }

  public DoNotRaiseEventsTooOftenAssistant(int waitingMilliSeconds = 600)
  {
    this.WaitingMilliSeconds = waitingMilliSeconds;
    this._waitingTimer = new Timer((TimerCallback) (p => this.Idled((object) this, EventArgs.Empty)));
  }

  public void EventRaised() => this._waitingTimer.Change(this.WaitingMilliSeconds, -1);
}
