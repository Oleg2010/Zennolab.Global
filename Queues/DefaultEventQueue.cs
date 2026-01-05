// Decompiled with JetBrains decompiler
// Type: Global.Queues.DefaultEventQueue
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using NLog;
using System;
using System.Threading;

#nullable disable
namespace Global.Queues;

public class DefaultEventQueue : EventQueue<Action>
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  private int _timeout;
  private readonly string _name;

  public DefaultEventQueue(string name, int timeout = 30)
  {
    this._name = name;
    this._timeout = timeout;
    this.StartEventThread();
  }

  public int Timeout
  {
    get => this._timeout;
    set => this._timeout = value;
  }

  public override void Enqueue(Action value) => base.Enqueue(value);

  public void ReplaceEnqueue(Action value)
  {
    lock (this._syncObj)
    {
      this._queue.Clear();
      this._queue.Add(value);
      if (this._queue.Count <= this._maxCount)
        return;
      this._maxCount = this._queue.Count;
      this.MaxCount();
    }
  }

  protected void StartEventThread()
  {
    new Thread((ParameterizedThreadStart) (o =>
    {
      while (true)
      {
        for (Action action1 = this.Dequeue(); action1 != null; action1 = this.Dequeue())
        {
          Action action2 = action1;
          try
          {
            action2();
          }
          catch (Exception ex)
          {
            DefaultEventQueue._log.Debug(ex, "Error in {0} DefaultEventQueue.EventThread", new object[1]
            {
              (object) this._name
            });
          }
        }
        Thread.Sleep(this._timeout);
      }
    }))
    {
      Name = this._name,
      IsBackground = true
    }.Start();
  }
}
