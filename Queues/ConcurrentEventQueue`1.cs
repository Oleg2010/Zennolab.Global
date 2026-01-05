// Decompiled with JetBrains decompiler
// Type: Global.Queues.ConcurrentEventQueue`1
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using NLog;
using System;
using System.Collections.Concurrent;
using System.Threading;

#nullable disable
namespace Global.Queues;

public class ConcurrentEventQueue<T> where T : class
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  private int _timeout;
  private readonly string _name;
  private readonly Action<T> _action;
  private ConcurrentQueue<T> _queue = new ConcurrentQueue<T>();

  public ConcurrentEventQueue(string name, Action<T> action, int timeout = 30)
  {
    this._name = name;
    this._action = action;
    this._timeout = timeout;
    this.StartEventThread();
  }

  public int Timeout
  {
    get => this._timeout;
    set => this._timeout = value;
  }

  public virtual void Enqueue(T value) => this._queue.Enqueue(value);

  public virtual void EnqueueArray(T[] values)
  {
    if (values == null || values.Length == 0)
      return;
    foreach (T obj in values)
      this._queue.Enqueue(obj);
  }

  public virtual T Dequeue()
  {
    T result;
    return this._queue.TryDequeue(out result) ? result : default (T);
  }

  protected void StartEventThread()
  {
    new Thread((ParameterizedThreadStart) (o =>
    {
      while (true)
      {
        for (T obj1 = this.Dequeue(); (object) obj1 != null; obj1 = this.Dequeue())
        {
          T obj2 = obj1;
          try
          {
            this._action(obj2);
          }
          catch (Exception ex)
          {
            ConcurrentEventQueue<T>._log.Debug(ex, "Error in {0} ConcurrentEventQueue.EventThread", new object[1]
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
