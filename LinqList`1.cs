// Decompiled with JetBrains decompiler
// Type: Global.LinqList`1
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Collections;
using System.Collections.Generic;

#nullable disable
namespace Global;

public class LinqList<T> : IEnumerable<T>, IEnumerable
{
  private IEnumerable _items;

  public LinqList(IEnumerable items) => this._items = items;

  IEnumerator<T> IEnumerable<T>.GetEnumerator()
  {
    foreach (T obj in this._items)
      yield return obj;
  }

  IEnumerator IEnumerable.GetEnumerator() => (IEnumerator) ((IEnumerable<T>) this).GetEnumerator();
}
