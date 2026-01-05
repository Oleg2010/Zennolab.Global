// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Utilities.ThreadSafeStore`2
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Threading;

#nullable disable
namespace Global.ZennoLab.Json.Utilities;

internal class ThreadSafeStore<TKey, TValue>
{
  private readonly object _lock = new object();
  private Dictionary<TKey, TValue> _store;
  private readonly Func<TKey, TValue> _creator;

  public ThreadSafeStore(Func<TKey, TValue> creator)
  {
    this._creator = creator ?? throw new ArgumentNullException(nameof (creator));
    this._store = new Dictionary<TKey, TValue>();
  }

  public TValue Get(TKey key)
  {
    TValue obj;
    return !this._store.TryGetValue(key, out obj) ? this.AddValue(key) : obj;
  }

  private TValue AddValue(TKey key)
  {
    TValue obj1 = this._creator(key);
    lock (this._lock)
    {
      if (this._store == null)
      {
        this._store = new Dictionary<TKey, TValue>()
        {
          [key] = obj1
        };
      }
      else
      {
        TValue obj2;
        if (this._store.TryGetValue(key, out obj2))
          return obj2;
        Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>((IDictionary<TKey, TValue>) this._store)
        {
          [key] = obj1
        };
        Thread.MemoryBarrier();
        this._store = dictionary;
      }
      return obj1;
    }
  }
}
