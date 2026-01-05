// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Serialization.DefaultReferenceResolver
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Utilities;
using System;
using System.Globalization;

#nullable disable
namespace Global.ZennoLab.Json.Serialization;

internal class DefaultReferenceResolver : IReferenceResolver
{
  private int _referenceCount;

  private BidirectionalDictionary<string, object> GetMappings(object context)
  {
    JsonSerializerInternalBase serializerInternalBase1;
    switch (context)
    {
      case JsonSerializerInternalBase serializerInternalBase2:
        serializerInternalBase1 = serializerInternalBase2;
        break;
      case JsonSerializerProxy jsonSerializerProxy:
        serializerInternalBase1 = jsonSerializerProxy.GetInternalSerializer();
        break;
      default:
        throw new JsonException("The DefaultReferenceResolver can only be used internally.");
    }
    return serializerInternalBase1.DefaultReferenceMappings;
  }

  public object ResolveReference(object context, string reference)
  {
    object second;
    this.GetMappings(context).TryGetByFirst(reference, out second);
    return second;
  }

  public string GetReference(object context, object value)
  {
    BidirectionalDictionary<string, object> mappings = this.GetMappings(context);
    string first;
    if (!mappings.TryGetBySecond(value, out first))
    {
      ++this._referenceCount;
      first = this._referenceCount.ToString((IFormatProvider) CultureInfo.InvariantCulture);
      mappings.Set(first, value);
    }
    return first;
  }

  public void AddReference(object context, string reference, object value)
  {
    this.GetMappings(context).Set(reference, value);
  }

  public bool IsReferenced(object context, object value)
  {
    return this.GetMappings(context).TryGetBySecond(value, out string _);
  }
}
