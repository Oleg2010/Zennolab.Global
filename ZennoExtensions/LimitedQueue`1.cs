// Decompiled with JetBrains decompiler
// Type: Global.ZennoExtensions.LimitedQueue`1
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Collections.Generic;

#nullable disable
namespace Global.ZennoExtensions;

public class LimitedQueue<T> : Queue<T>
{
  private readonly int _maxCapacity;

  public LimitedQueue(int maxCapacity) => this._maxCapacity = maxCapacity;

  public new void Enqueue(T item)
  {
    if (this.Count >= this._maxCapacity)
      this.Dequeue();
    base.Enqueue(item);
  }
}
