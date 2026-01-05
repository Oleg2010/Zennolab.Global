// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Serialization.JsonPropertyCollection
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Utilities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;

#nullable disable
namespace Global.ZennoLab.Json.Serialization;

public class JsonPropertyCollection : KeyedCollection<string, JsonProperty>
{
  private readonly Type _type;
  private readonly List<JsonProperty> _list;

  public JsonPropertyCollection(Type type)
    : base((IEqualityComparer<string>) StringComparer.Ordinal)
  {
    ValidationUtils.ArgumentNotNull((object) type, nameof (type));
    this._type = type;
    this._list = (List<JsonProperty>) this.Items;
  }

  protected override string GetKeyForItem(JsonProperty item) => item.PropertyName;

  public void AddProperty(JsonProperty property)
  {
    if (this.Contains(property.PropertyName))
    {
      if (property.Ignored)
        return;
      JsonProperty jsonProperty = this[property.PropertyName];
      bool flag = true;
      if (jsonProperty.Ignored)
      {
        this.Remove(jsonProperty);
        flag = false;
      }
      else if (property.DeclaringType != (Type) null && jsonProperty.DeclaringType != (Type) null)
      {
        if (property.DeclaringType.IsSubclassOf(jsonProperty.DeclaringType) || jsonProperty.DeclaringType.IsInterface() && property.DeclaringType.ImplementInterface(jsonProperty.DeclaringType))
        {
          this.Remove(jsonProperty);
          flag = false;
        }
        if (jsonProperty.DeclaringType.IsSubclassOf(property.DeclaringType) || property.DeclaringType.IsInterface() && jsonProperty.DeclaringType.ImplementInterface(property.DeclaringType))
          return;
      }
      if (flag)
        throw new JsonSerializationException("A member with the name '{0}' already exists on '{1}'. Use the JsonPropertyAttribute to specify another name.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) property.PropertyName, (object) this._type));
    }
    this.Add(property);
  }

  public JsonProperty GetClosestMatchProperty(string propertyName)
  {
    return this.GetProperty(propertyName, StringComparison.Ordinal) ?? this.GetProperty(propertyName, StringComparison.OrdinalIgnoreCase);
  }

  private bool TryGetValue(string key, out JsonProperty item)
  {
    if (this.Dictionary != null)
      return this.Dictionary.TryGetValue(key, out item);
    item = (JsonProperty) null;
    return false;
  }

  public JsonProperty GetProperty(string propertyName, StringComparison comparisonType)
  {
    if (comparisonType == StringComparison.Ordinal)
    {
      JsonProperty jsonProperty;
      return this.TryGetValue(propertyName, out jsonProperty) ? jsonProperty : (JsonProperty) null;
    }
    for (int index = 0; index < this._list.Count; ++index)
    {
      JsonProperty property = this._list[index];
      if (string.Equals(propertyName, property.PropertyName, comparisonType))
        return property;
    }
    return (JsonProperty) null;
  }
}
