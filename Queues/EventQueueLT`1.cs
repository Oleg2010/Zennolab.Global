// Decompiled with JetBrains decompiler
// Type: Global.Queues.EventQueueLT`1
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.Threads;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

#nullable disable
namespace Global.Queues;

public class EventQueueLT<T> where T : class
{
  protected static readonly Logger _log = LogManager.GetCurrentClassLogger();
  protected List<Tuple<T, Action<T>>> _queue = new List<Tuple<T, Action<T>>>();
  protected LockMgr _syncMgr = new LockMgr();
  protected int _maxCount;
  protected int _timeout;
  protected readonly string _name;
  protected Thread _thread;
  protected int _threadLive;
  protected int _maxIdleCount;
  protected int _idleCount;

  public EventQueueLT(string name, int timeout = 30, int threadLive = 5000)
  {
    this._maxCount = 0;
    this._name = name;
    this._timeout = timeout;
    this._threadLive = threadLive;
    this._maxIdleCount = this._threadLive / this._timeout;
    this._idleCount = 0;
  }

  public int Timeout
  {
    get => this._timeout;
    set
    {
      this._timeout = value;
      this._maxIdleCount = this._threadLive / this._timeout;
      this._idleCount = 0;
    }
  }

  public virtual void Enqueue(T value, Action<T> action)
  {
    using (this._syncMgr.HighLock())
    {
      this._queue.Add(new Tuple<T, Action<T>>(value, action));
      if (this._queue.Count > this._maxCount)
      {
        this._maxCount = this._queue.Count;
        this.MaxCount();
      }
      this._idleCount = 0;
      this.StartEventThread();
    }
  }

  public virtual void ReplaceEnqueue(T value, Action<T> action)
  {
    using (this._syncMgr.HighLock())
    {
      this._queue.RemoveAll((Predicate<Tuple<T, Action<T>>>) (o => o.Item1.Equals((object) value)));
      this._queue.Add(new Tuple<T, Action<T>>(value, action));
      if (this._queue.Count > this._maxCount)
      {
        this._maxCount = this._queue.Count;
        this.MaxCount();
      }
      this._idleCount = 0;
      this.StartEventThread();
    }
  }

  public virtual Tuple<T, Action<T>> Dequeue()
  {
    using (this._syncMgr.Lock(false))
    {
      Tuple<T, Action<T>> tuple;
      if (this._queue.Count == 0)
      {
        tuple = (Tuple<T, Action<T>>) null;
      }
      else
      {
        tuple = this._queue.First<Tuple<T, Action<T>>>();
        this._queue.RemoveAt(0);
      }
      return tuple;
    }
  }

  public virtual void MaxCount()
  {
  }

  protected void StartEventThread()
  {
    if (this._thread != null && this._thread.IsAlive)
      return;
    this._thread = new Thread((ParameterizedThreadStart) (o =>
    {
      this._idleCount = 0;
      while (true)
      {
        ++this._idleCount;
        for (Tuple<T, Action<T>> tuple1 = this.Dequeue(); tuple1 != null; tuple1 = this.Dequeue())
        {
          this._idleCount = 0;
          Tuple<T, Action<T>> tuple2 = tuple1;
          try
          {
            tuple2.Item2(tuple2.Item1);
          }
          catch (Exception ex)
          {
            EventQueueLT<T>._log.Debug(ex, "Error in {0} EventQueueLT.EventThread", new object[1]
            {
              (object) this._name
            });
          }
        }
        using (this._syncMgr.Lock(false))
        {
          if (this._idleCount > this._maxIdleCount)
            break;
        }
        Thread.Sleep(this._timeout);
      }
    }))
    {
      Name = this._name,
      IsBackground = true
    };
    this._thread.Start();
  }
}
