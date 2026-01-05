// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Converters.EntityKeyMemberConverter
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Serialization;
using Global.ZennoLab.Json.Utilities;
using System;
using System.Globalization;

#nullable disable
namespace Global.ZennoLab.Json.Converters;

public class EntityKeyMemberConverter : JsonConverter
{
  private const string ENTITYKEYMEMBERFULLTYPENAME = "System.Data.EntityKeyMember";
  private const string KEYPROPERTYNAME = "Key";
  private const string TYPEPROPERTYNAME = "Type";
  private const string VALUEPROPERTYNAME = "Value";
  private static ReflectionObject _reflectionObject;

  public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
  {
    EntityKeyMemberConverter.EnsureReflectionObject(value.GetType());
    DefaultContractResolver contractResolver = serializer.ContractResolver as DefaultContractResolver;
    string str = (string) EntityKeyMemberConverter._reflectionObject.GetValue(value, "Key");
    object obj = EntityKeyMemberConverter._reflectionObject.GetValue(value, "Value");
    Type type = obj?.GetType();
    writer.WriteStartObject();
    writer.WritePropertyName(contractResolver != null ? contractResolver.GetResolvedPropertyName("Key") : "Key");
    writer.WriteValue(str);
    writer.WritePropertyName(contractResolver != null ? contractResolver.GetResolvedPropertyName("Type") : "Type");
    writer.WriteValue(type?.FullName);
    writer.WritePropertyName(contractResolver != null ? contractResolver.GetResolvedPropertyName("Value") : "Value");
    if (type != (Type) null)
    {
      string s;
      if (JsonSerializerInternalWriter.TryConvertToString(obj, type, out s))
        writer.WriteValue(s);
      else
        writer.WriteValue(obj);
    }
    else
      writer.WriteNull();
    writer.WriteEndObject();
  }

  private static void ReadAndAssertProperty(JsonReader reader, string propertyName)
  {
    reader.ReadAndAssert();
    if (reader.TokenType != JsonToken.PropertyName || !string.Equals(reader.Value.ToString(), propertyName, StringComparison.OrdinalIgnoreCase))
      throw new JsonSerializationException("Expected JSON property '{0}'.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) propertyName));
  }

  public override object ReadJson(
    JsonReader reader,
    Type objectType,
    object existingValue,
    JsonSerializer serializer)
  {
    EntityKeyMemberConverter.EnsureReflectionObject(objectType);
    object target = EntityKeyMemberConverter._reflectionObject.Creator();
    EntityKeyMemberConverter.ReadAndAssertProperty(reader, "Key");
    reader.ReadAndAssert();
    EntityKeyMemberConverter._reflectionObject.SetValue(target, "Key", (object) reader.Value.ToString());
    EntityKeyMemberConverter.ReadAndAssertProperty(reader, "Type");
    reader.ReadAndAssert();
    Type type = Type.GetType(reader.Value.ToString());
    EntityKeyMemberConverter.ReadAndAssertProperty(reader, "Value");
    reader.ReadAndAssert();
    EntityKeyMemberConverter._reflectionObject.SetValue(target, "Value", serializer.Deserialize(reader, type));
    reader.ReadAndAssert();
    return target;
  }

  private static void EnsureReflectionObject(Type objectType)
  {
    if (EntityKeyMemberConverter._reflectionObject != null)
      return;
    EntityKeyMemberConverter._reflectionObject = ReflectionObject.Create(objectType, "Key", "Value");
  }

  public override bool CanConvert(Type objectType)
  {
    return objectType.AssignableToTypeName("System.Data.EntityKeyMember");
  }
}
