// Decompiled with JetBrains decompiler
// Type: Global.Queues.ConcurrentKeyValueEventQueue`2
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using NLog;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

#nullable disable
namespace Global.Queues;

public class ConcurrentKeyValueEventQueue<K, T> where T : class
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  private int _timeout;
  private readonly string _name;
  private readonly Action<K, ConcurrentQueue<T>> _action;
  private ConcurrentDictionary<K, ConcurrentQueue<T>> _queues = new ConcurrentDictionary<K, ConcurrentQueue<T>>();

  public ConcurrentKeyValueEventQueue(
    string name,
    Action<K, ConcurrentQueue<T>> action,
    int timeout = 30)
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

  public virtual void Enqueue(K key, T value)
  {
    lock (this._queues)
      this._queues.GetOrAdd(key, (Func<K, ConcurrentQueue<T>>) (k => new ConcurrentQueue<T>())).Enqueue(value);
  }

  public virtual void EnqueueArray(K key, T[] values)
  {
    if (values == null || values.Length == 0)
      return;
    lock (this._queues)
    {
      ConcurrentQueue<T> orAdd = this._queues.GetOrAdd(key, (Func<K, ConcurrentQueue<T>>) (k => new ConcurrentQueue<T>()));
      foreach (T obj in values)
        orAdd.Enqueue(obj);
    }
  }

  protected void StartEventThread()
  {
    new Thread((ParameterizedThreadStart) (o =>
    {
      bool flag = false;
      List<K> kList = (List<K>) null;
      ConcurrentQueue<T> concurrentQueue = (ConcurrentQueue<T>) null;
      while (true)
      {
        lock (this._queues)
          kList = this._queues.Keys.ToList<K>();
        foreach (K key in kList)
        {
          lock (this._queues)
            flag = this._queues.TryRemove(key, out concurrentQueue);
          if (flag)
          {
            try
            {
              this._action(key, concurrentQueue);
              concurrentQueue = (ConcurrentQueue<T>) null;
            }
            catch (Exception ex)
            {
              ConcurrentKeyValueEventQueue<K, T>._log.Debug(ex, "Error in {0} ConcurrentKeyValueEventQueue.EventThread", new object[1]
              {
                (object) this._name
              });
            }
          }
        }
        kList = (List<K>) null;
        Thread.Sleep(this._timeout);
      }
    }))
    {
      Name = this._name,
      IsBackground = true
    }.Start();
  }
}
