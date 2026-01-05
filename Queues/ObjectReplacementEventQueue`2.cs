// Decompiled with JetBrains decompiler
// Type: Global.Queues.ObjectReplacementEventQueue`2
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Global.Queues;

public class ObjectReplacementEventQueue<T1, T2>
{
  protected Dictionary<T1, T2> _queue;
  protected object _syncObj = new object();

  public ObjectReplacementEventQueue() => this._queue = new Dictionary<T1, T2>();

  public int Count => this._queue.Count;

  public bool Contains(T1 key)
  {
    lock (this._syncObj)
      return this._queue.ContainsKey(key);
  }

  public void Enqueue(T1 key, T2 value)
  {
    lock (this._syncObj)
    {
      this._queue.Remove(key);
      this._queue.Add(key, value);
    }
  }

  public T2 Dequeue()
  {
    lock (this._syncObj)
    {
      if (!this._queue.Any<KeyValuePair<T1, T2>>())
        return default (T2);
      KeyValuePair<T1, T2> keyValuePair = this._queue.First<KeyValuePair<T1, T2>>();
      this._queue.Remove(keyValuePair.Key);
      return keyValuePair.Value;
    }
  }
}
