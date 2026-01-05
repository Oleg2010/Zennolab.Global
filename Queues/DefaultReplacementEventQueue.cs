// Decompiled with JetBrains decompiler
// Type: Global.Queues.DefaultReplacementEventQueue
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using NLog;
using System;
using System.Threading;

#nullable disable
namespace Global.Queues;

public class DefaultReplacementEventQueue : EventQueue<Action>, IDisposable
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  private int _timeout;
  private readonly string _name;
  private Thread _eventThread;
  private bool _isStartEventThreadDone;

  public DefaultReplacementEventQueue(string name, int timeout = 30)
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

  protected void StartEventThread()
  {
    this._isStartEventThreadDone = false;
    this._eventThread = new Thread((ParameterizedThreadStart) (o =>
    {
      while (!this._isStartEventThreadDone)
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
            DefaultReplacementEventQueue._log.Debug(ex, "Error in {0} DefaultReplacementEventQueue.EventThread", new object[1]
            {
              (object) this._name
            });
          }
        }
        try
        {
          Thread.Sleep(this._timeout);
        }
        catch (ThreadAbortException ex)
        {
        }
      }
    }))
    {
      Name = this._name,
      IsBackground = true
    };
    this._eventThread.Start();
  }

  public override void Enqueue(Action value)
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

  public void Dispose()
  {
    this._isStartEventThreadDone = true;
    try
    {
      this._eventThread?.Join(this._timeout);
    }
    catch (ThreadStateException ex)
    {
    }
  }
}
