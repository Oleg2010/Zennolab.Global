// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.HtmlAgilityPack.HtmlAttributeCollection
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections;
using System.Collections.Generic;

#nullable disable
namespace Global.Zennolab.HtmlAgilityPack;

public class HtmlAttributeCollection : 
  IList<HtmlAttribute>,
  ICollection<HtmlAttribute>,
  IEnumerable<HtmlAttribute>,
  IEnumerable
{
  internal Dictionary<string, HtmlAttribute> Hashitems = new Dictionary<string, HtmlAttribute>();
  private HtmlNode _ownernode;
  private List<HtmlAttribute> items = new List<HtmlAttribute>();

  internal HtmlAttributeCollection(HtmlNode ownernode) => this._ownernode = ownernode;

  public HtmlAttribute this[string name]
  {
    get
    {
      if (name == null)
        throw new ArgumentNullException(nameof (name));
      HtmlAttribute htmlAttribute;
      return !this.Hashitems.TryGetValue(name.ToLower(), out htmlAttribute) ? (HtmlAttribute) null : htmlAttribute;
    }
    set => this.Append(value);
  }

  public int Count => this.items.Count;

  public bool IsReadOnly => false;

  public HtmlAttribute this[int index]
  {
    get => this.items[index];
    set => this.items[index] = value;
  }

  public void Add(HtmlAttribute item) => this.Append(item);

  void ICollection<HtmlAttribute>.Clear() => this.items.Clear();

  public bool Contains(HtmlAttribute item) => this.items.Contains(item);

  public void CopyTo(HtmlAttribute[] array, int arrayIndex) => this.items.CopyTo(array, arrayIndex);

  IEnumerator<HtmlAttribute> IEnumerable<HtmlAttribute>.GetEnumerator()
  {
    return (IEnumerator<HtmlAttribute>) this.items.GetEnumerator();
  }

  IEnumerator IEnumerable.GetEnumerator() => (IEnumerator) this.items.GetEnumerator();

  public int IndexOf(HtmlAttribute item) => this.items.IndexOf(item);

  public void Insert(int index, HtmlAttribute item)
  {
    this.Hashitems[item.Name] = item != null ? item : throw new ArgumentNullException(nameof (item));
    item._ownernode = this._ownernode;
    this.items.Insert(index, item);
    this._ownernode.SetChanged();
  }

  bool ICollection<HtmlAttribute>.Remove(HtmlAttribute item) => this.items.Remove(item);

  public void RemoveAt(int index)
  {
    this.Hashitems.Remove(this.items[index].Name);
    this.items.RemoveAt(index);
    this._ownernode.SetChanged();
  }

  public void Add(string name, string value) => this.Append(name, value);

  public HtmlAttribute Append(HtmlAttribute newAttribute)
  {
    this.Hashitems[newAttribute.Name] = newAttribute != null ? newAttribute : throw new ArgumentNullException(nameof (newAttribute));
    newAttribute._ownernode = this._ownernode;
    this.items.Add(newAttribute);
    this._ownernode.SetChanged();
    return newAttribute;
  }

  public HtmlAttribute Append(string name)
  {
    return this.Append(this._ownernode._ownerdocument.CreateAttribute(name));
  }

  public HtmlAttribute Append(string name, string value)
  {
    return this.Append(this._ownernode._ownerdocument.CreateAttribute(name, value));
  }

  public bool Contains(string name)
  {
    for (int index = 0; index < this.items.Count; ++index)
    {
      if (this.items[index].Name.Equals(name.ToLower()))
        return true;
    }
    return false;
  }

  public HtmlAttribute Prepend(HtmlAttribute newAttribute)
  {
    this.Insert(0, newAttribute);
    return newAttribute;
  }

  public void Remove(HtmlAttribute attribute)
  {
    int index = attribute != null ? this.GetAttributeIndex(attribute) : throw new ArgumentNullException(nameof (attribute));
    if (index == -1)
      throw new IndexOutOfRangeException();
    this.RemoveAt(index);
  }

  public void Remove(string name)
  {
    string str = name != null ? name.ToLower() : throw new ArgumentNullException(nameof (name));
    for (int index = 0; index < this.items.Count; ++index)
    {
      if (this.items[index].Name == str)
        this.RemoveAt(index);
    }
  }

  public void RemoveAll()
  {
    this.Hashitems.Clear();
    this.items.Clear();
    this._ownernode.SetChanged();
  }

  public IEnumerable<HtmlAttribute> AttributesWithName(string attributeName)
  {
    attributeName = attributeName.ToLower();
    for (int i = 0; i < this.items.Count; ++i)
    {
      if (this.items[i].Name.Equals(attributeName))
        yield return this.items[i];
    }
  }

  public void Remove() => this.items.Clear();

  internal void Clear()
  {
    this.Hashitems.Clear();
    this.items.Clear();
  }

  internal int GetAttributeIndex(HtmlAttribute attribute)
  {
    if (attribute == null)
      throw new ArgumentNullException(nameof (attribute));
    for (int index = 0; index < this.items.Count; ++index)
    {
      if (this.items[index] == attribute)
        return index;
    }
    return -1;
  }

  internal int GetAttributeIndex(string name)
  {
    string str = name != null ? name.ToLower() : throw new ArgumentNullException(nameof (name));
    for (int index = 0; index < this.items.Count; ++index)
    {
      if (this.items[index].Name == str)
        return index;
    }
    return -1;
  }
}
