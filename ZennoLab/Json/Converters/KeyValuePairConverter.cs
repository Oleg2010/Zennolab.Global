// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Converters.KeyValuePairConverter
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Serialization;
using Global.ZennoLab.Json.Utilities;
using System;
using System.Collections.Generic;
using System.Reflection;

#nullable disable
namespace Global.ZennoLab.Json.Converters;

public class KeyValuePairConverter : JsonConverter
{
  private const string KEYNAME = "Key";
  private const string VALUENAME = "Value";
  private static readonly ThreadSafeStore<Type, ReflectionObject> _reflectionObjectPerType = new ThreadSafeStore<Type, ReflectionObject>(new Func<Type, ReflectionObject>(KeyValuePairConverter.InitializeReflectionObject));

  private static ReflectionObject InitializeReflectionObject(Type t)
  {
    Type[] genericArguments = t.GetGenericArguments();
    Type type1 = ((IList<Type>) genericArguments)[0];
    Type type2 = ((IList<Type>) genericArguments)[1];
    return ReflectionObject.Create(t, (MethodBase) t.GetConstructor(new Type[2]
    {
      type1,
      type2
    }), "Key", "Value");
  }

  public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
  {
    ReflectionObject reflectionObject = KeyValuePairConverter._reflectionObjectPerType.Get(value.GetType());
    DefaultContractResolver contractResolver = serializer.ContractResolver as DefaultContractResolver;
    writer.WriteStartObject();
    writer.WritePropertyName(contractResolver != null ? contractResolver.GetResolvedPropertyName("Key") : "Key");
    serializer.Serialize(writer, reflectionObject.GetValue(value, "Key"), reflectionObject.GetType("Key"));
    writer.WritePropertyName(contractResolver != null ? contractResolver.GetResolvedPropertyName("Value") : "Value");
    serializer.Serialize(writer, reflectionObject.GetValue(value, "Value"), reflectionObject.GetType("Value"));
    writer.WriteEndObject();
  }

  public override object ReadJson(
    JsonReader reader,
    Type objectType,
    object existingValue,
    JsonSerializer serializer)
  {
    if (reader.TokenType == JsonToken.Null)
    {
      if (!ReflectionUtils.IsNullableType(objectType))
        throw JsonSerializationException.Create(reader, "Cannot convert null value to KeyValuePair.");
      return (object) null;
    }
    object obj1 = (object) null;
    object obj2 = (object) null;
    reader.ReadAndAssert();
    Type key = ReflectionUtils.IsNullableType(objectType) ? Nullable.GetUnderlyingType(objectType) : objectType;
    ReflectionObject reflectionObject = KeyValuePairConverter._reflectionObjectPerType.Get(key);
    while (reader.TokenType == JsonToken.PropertyName)
    {
      string a = reader.Value.ToString();
      if (string.Equals(a, "Key", StringComparison.OrdinalIgnoreCase))
      {
        reader.ReadAndAssert();
        obj1 = serializer.Deserialize(reader, reflectionObject.GetType("Key"));
      }
      else if (string.Equals(a, "Value", StringComparison.OrdinalIgnoreCase))
      {
        reader.ReadAndAssert();
        obj2 = serializer.Deserialize(reader, reflectionObject.GetType("Value"));
      }
      else
        reader.Skip();
      reader.ReadAndAssert();
    }
    return reflectionObject.Creator(obj1, obj2);
  }

  public override bool CanConvert(Type objectType)
  {
    Type type = ReflectionUtils.IsNullableType(objectType) ? Nullable.GetUnderlyingType(objectType) : objectType;
    return type.IsValueType() && type.IsGenericType() && type.GetGenericTypeDefinition() == typeof (KeyValuePair<,>);
  }
}
