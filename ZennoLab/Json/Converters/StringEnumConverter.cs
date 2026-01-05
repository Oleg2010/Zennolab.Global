// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Converters.StringEnumConverter
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Utilities;
using System;
using System.Globalization;

#nullable disable
namespace Global.ZennoLab.Json.Converters;

public class StringEnumConverter : JsonConverter
{
  public bool CamelCaseText { get; set; }

  public bool AllowIntegerValues { get; set; }

  public StringEnumConverter() => this.AllowIntegerValues = true;

  public StringEnumConverter(bool camelCaseText)
    : this()
  {
    this.CamelCaseText = camelCaseText;
  }

  public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
  {
    if (value == null)
    {
      writer.WriteNull();
    }
    else
    {
      Enum @enum = (Enum) value;
      string enumText = @enum.ToString("G");
      if (char.IsNumber(enumText[0]) || enumText[0] == '-')
      {
        writer.WriteValue(value);
      }
      else
      {
        string enumName = EnumUtils.ToEnumName(@enum.GetType(), enumText, this.CamelCaseText);
        writer.WriteValue(enumName);
      }
    }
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
        throw JsonSerializationException.Create(reader, "Cannot convert null value to {0}.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) objectType));
      return (object) null;
    }
    bool isNullable = ReflectionUtils.IsNullableType(objectType);
    Type type = isNullable ? Nullable.GetUnderlyingType(objectType) : objectType;
    try
    {
      if (reader.TokenType == JsonToken.String)
        return EnumUtils.ParseEnumName(reader.Value.ToString(), isNullable, type);
      if (reader.TokenType == JsonToken.Integer)
      {
        if (!this.AllowIntegerValues)
          throw JsonSerializationException.Create(reader, "Integer value {0} is not allowed.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, reader.Value));
        return ConvertUtils.ConvertOrCast(reader.Value, CultureInfo.InvariantCulture, type);
      }
    }
    catch (Exception ex)
    {
      throw JsonSerializationException.Create(reader, "Error converting value {0} to type '{1}'.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) MiscellaneousUtils.FormatValueForPrint(reader.Value), (object) objectType), ex);
    }
    throw JsonSerializationException.Create(reader, "Unexpected token {0} when parsing enum.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) reader.TokenType));
  }

  public override bool CanConvert(Type objectType)
  {
    return (ReflectionUtils.IsNullableType(objectType) ? Nullable.GetUnderlyingType(objectType) : objectType).IsEnum();
  }
}
