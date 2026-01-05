// Decompiled with JetBrains decompiler
// Type: Global.ZennoExtensions.LimitedConcurrentQueue`1
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.Args;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

#nullable disable
namespace Global.ZennoExtensions;

public class LimitedConcurrentQueue<T> : ConcurrentQueue<T>
{
  private readonly int _maxCapacity;

  public event EventHandler<ItemRemovedArgs> ItemRemoved;

  public LimitedConcurrentQueue(int maxCapacity) => this._maxCapacity = maxCapacity;

  public int MaxCapacity => this._maxCapacity;

  public new void Enqueue(T item)
  {
    if (this.Count >= this._maxCapacity)
    {
      T result;
      this.TryDequeue(out result);
      EventHandler<ItemRemovedArgs> itemRemoved = this.ItemRemoved;
      if (itemRemoved != null)
        itemRemoved((object) this, new ItemRemovedArgs((object) result));
    }
    base.Enqueue(item);
  }

  public bool TryArrayDequeue(int countElements, out T[] result)
  {
    List<T> objList = new List<T>();
    T result1;
    while (objList.Count < countElements && this.TryDequeue(out result1))
      objList.Add(result1);
    result = objList.ToArray();
    return objList.Count > 0;
  }
}
