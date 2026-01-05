// Decompiled with JetBrains decompiler
// Type: Global.Queues.EventQueue`1
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Global.Queues;

public class EventQueue<T> where T : class
{
  protected int _maxCount;
  protected List<T> _queue;
  protected object _syncObj = new object();
  private static readonly Lazy<EventQueue<T>> _instance = new Lazy<EventQueue<T>>((Func<EventQueue<T>>) (() => new EventQueue<T>()));

  protected EventQueue()
  {
    this._queue = new List<T>();
    this._maxCount = 0;
  }

  public static EventQueue<T> Instance => EventQueue<T>._instance.Value;

  public virtual void Enqueue(T value)
  {
    lock (this._syncObj)
    {
      this._queue.Add(value);
      if (this._queue.Count <= this._maxCount)
        return;
      this._maxCount = this._queue.Count;
      this.MaxCount();
    }
  }

  public virtual void EnqueueArray(T[] values)
  {
    if (values == null || values.Length == 0)
      return;
    lock (this._syncObj)
    {
      foreach (T obj in values)
        this._queue.Add(obj);
      if (this._queue.Count <= this._maxCount)
        return;
      this._maxCount = this._queue.Count;
      this.MaxCount();
    }
  }

  public virtual T Dequeue()
  {
    lock (this._syncObj)
    {
      T obj;
      if (this._queue.Count == 0)
      {
        obj = default (T);
      }
      else
      {
        obj = this._queue.First<T>();
        this._queue.RemoveAt(0);
      }
      return obj;
    }
  }

  public virtual T[] DequeueArray(int minCount = 100)
  {
    if (minCount <= 0)
      return new T[0];
    T[] objArray = (T[]) null;
    lock (this._syncObj)
    {
      int count1 = this._queue.Count;
      int count2 = Math.Min(minCount, count1);
      objArray = this._queue.GetRange(0, count2).ToArray();
      this._queue.RemoveRange(0, count2);
    }
    return objArray ?? new T[0];
  }

  public virtual void MaxCount()
  {
  }
}
