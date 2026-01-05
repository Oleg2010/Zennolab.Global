// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.HtmlAgilityPack.MixedCodeDocumentFragmentList
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections;
using System.Collections.Generic;

#nullable disable
namespace Global.Zennolab.HtmlAgilityPack;

public class MixedCodeDocumentFragmentList : IEnumerable
{
  private MixedCodeDocument _doc;
  private IList<MixedCodeDocumentFragment> _items = (IList<MixedCodeDocumentFragment>) new List<MixedCodeDocumentFragment>();

  internal MixedCodeDocumentFragmentList(MixedCodeDocument doc) => this._doc = doc;

  public MixedCodeDocument Doc => this._doc;

  public int Count => this._items.Count;

  public MixedCodeDocumentFragment this[int index] => this._items[index];

  IEnumerator IEnumerable.GetEnumerator() => (IEnumerator) this.GetEnumerator();

  public void Append(MixedCodeDocumentFragment newFragment)
  {
    if (newFragment == null)
      throw new ArgumentNullException(nameof (newFragment));
    this._items.Add(newFragment);
  }

  public MixedCodeDocumentFragmentList.MixedCodeDocumentFragmentEnumerator GetEnumerator()
  {
    return new MixedCodeDocumentFragmentList.MixedCodeDocumentFragmentEnumerator(this._items);
  }

  public void Prepend(MixedCodeDocumentFragment newFragment)
  {
    if (newFragment == null)
      throw new ArgumentNullException(nameof (newFragment));
    this._items.Insert(0, newFragment);
  }

  public void Remove(MixedCodeDocumentFragment fragment)
  {
    int index = fragment != null ? this.GetFragmentIndex(fragment) : throw new ArgumentNullException(nameof (fragment));
    if (index == -1)
      throw new IndexOutOfRangeException();
    this.RemoveAt(index);
  }

  public void RemoveAll() => this._items.Clear();

  public void RemoveAt(int index) => this._items.RemoveAt(index);

  internal void Clear() => this._items.Clear();

  internal int GetFragmentIndex(MixedCodeDocumentFragment fragment)
  {
    if (fragment == null)
      throw new ArgumentNullException(nameof (fragment));
    for (int index = 0; index < this._items.Count; ++index)
    {
      if (this._items[index] == fragment)
        return index;
    }
    return -1;
  }

  public class MixedCodeDocumentFragmentEnumerator : IEnumerator
  {
    private int _index;
    private IList<MixedCodeDocumentFragment> _items;

    internal MixedCodeDocumentFragmentEnumerator(IList<MixedCodeDocumentFragment> items)
    {
      this._items = items;
      this._index = -1;
    }

    public MixedCodeDocumentFragment Current => this._items[this._index];

    object IEnumerator.Current => (object) this.Current;

    public bool MoveNext()
    {
      ++this._index;
      return this._index < this._items.Count;
    }

    public void Reset() => this._index = -1;
  }
}
