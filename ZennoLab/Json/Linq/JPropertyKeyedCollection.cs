// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Linq.JPropertyKeyedCollection
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

#nullable disable
namespace Global.ZennoLab.Json.Linq;

internal class JPropertyKeyedCollection : Collection<JToken>
{
  private static readonly IEqualityComparer<string> _comparer = (IEqualityComparer<string>) StringComparer.Ordinal;
  private Dictionary<string, JToken> _dictionary;

  private void AddKey(string key, JToken item)
  {
    this.EnsureDictionary();
    this._dictionary[key] = item;
  }

  protected void ChangeItemKey(JToken item, string newKey)
  {
    string str = this.ContainsItem(item) ? this.GetKeyForItem(item) : throw new ArgumentException("The specified item does not exist in this KeyedCollection.");
    if (JPropertyKeyedCollection._comparer.Equals(str, newKey))
      return;
    if (newKey != null)
      this.AddKey(newKey, item);
    if (str == null)
      return;
    this.RemoveKey(str);
  }

  protected override void ClearItems()
  {
    base.ClearItems();
    if (this._dictionary == null)
      return;
    this._dictionary.Clear();
  }

  public bool Contains(string key)
  {
    if (key == null)
      throw new ArgumentNullException(nameof (key));
    return this._dictionary != null && this._dictionary.ContainsKey(key);
  }

  private bool ContainsItem(JToken item)
  {
    return this._dictionary != null && this._dictionary.TryGetValue(this.GetKeyForItem(item), out JToken _);
  }

  private void EnsureDictionary()
  {
    if (this._dictionary != null)
      return;
    this._dictionary = new Dictionary<string, JToken>(JPropertyKeyedCollection._comparer);
  }

  private string GetKeyForItem(JToken item) => ((JProperty) item).Name;

  protected override void InsertItem(int index, JToken item)
  {
    this.AddKey(this.GetKeyForItem(item), item);
    base.InsertItem(index, item);
  }

  public bool Remove(string key)
  {
    if (key == null)
      throw new ArgumentNullException(nameof (key));
    return this._dictionary != null && this._dictionary.ContainsKey(key) && this.Remove(this._dictionary[key]);
  }

  protected override void RemoveItem(int index)
  {
    this.RemoveKey(this.GetKeyForItem(this.Items[index]));
    base.RemoveItem(index);
  }

  private void RemoveKey(string key)
  {
    if (this._dictionary == null)
      return;
    this._dictionary.Remove(key);
  }

  protected override void SetItem(int index, JToken item)
  {
    string keyForItem1 = this.GetKeyForItem(item);
    string keyForItem2 = this.GetKeyForItem(this.Items[index]);
    if (JPropertyKeyedCollection._comparer.Equals(keyForItem2, keyForItem1))
    {
      if (this._dictionary != null)
        this._dictionary[keyForItem1] = item;
    }
    else
    {
      this.AddKey(keyForItem1, item);
      if (keyForItem2 != null)
        this.RemoveKey(keyForItem2);
    }
    base.SetItem(index, item);
  }

  public JToken this[string key]
  {
    get
    {
      if (key == null)
        throw new ArgumentNullException(nameof (key));
      return this._dictionary != null ? this._dictionary[key] : throw new KeyNotFoundException();
    }
  }

  public bool TryGetValue(string key, out JToken value)
  {
    if (this._dictionary != null)
      return this._dictionary.TryGetValue(key, out value);
    value = (JToken) null;
    return false;
  }

  public ICollection<string> Keys
  {
    get
    {
      this.EnsureDictionary();
      return (ICollection<string>) this._dictionary.Keys;
    }
  }

  public ICollection<JToken> Values
  {
    get
    {
      this.EnsureDictionary();
      return (ICollection<JToken>) this._dictionary.Values;
    }
  }

  public bool Compare(JPropertyKeyedCollection other)
  {
    if (this == other)
      return true;
    Dictionary<string, JToken> dictionary1 = this._dictionary;
    Dictionary<string, JToken> dictionary2 = other._dictionary;
    if (dictionary1 == null && dictionary2 == null)
      return true;
    if (dictionary1 == null)
      return dictionary2.Count == 0;
    if (dictionary2 == null)
      return dictionary1.Count == 0;
    if (dictionary1.Count != dictionary2.Count)
      return false;
    foreach (KeyValuePair<string, JToken> keyValuePair in dictionary1)
    {
      JToken jtoken;
      if (!dictionary2.TryGetValue(keyValuePair.Key, out jtoken))
        return false;
      JProperty jproperty1 = (JProperty) keyValuePair.Value;
      JProperty jproperty2 = (JProperty) jtoken;
      if (jproperty1.Value == null)
        return jproperty2.Value == null;
      if (!jproperty1.Value.DeepEquals(jproperty2.Value))
        return false;
    }
    return true;
  }
}
