// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Converters.BsonObjectIdConverter
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Bson;
using Global.ZennoLab.Json.Utilities;
using System;
using System.Globalization;

#nullable disable
namespace Global.ZennoLab.Json.Converters;

public class BsonObjectIdConverter : JsonConverter
{
  public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
  {
    BsonObjectId bsonObjectId = (BsonObjectId) value;
    if (writer is BsonWriter bsonWriter)
      bsonWriter.WriteObjectId(bsonObjectId.Value);
    else
      writer.WriteValue(bsonObjectId.Value);
  }

  public override object ReadJson(
    JsonReader reader,
    Type objectType,
    object existingValue,
    JsonSerializer serializer)
  {
    return reader.TokenType == JsonToken.Bytes ? (object) new BsonObjectId((byte[]) reader.Value) : throw new JsonSerializationException("Expected Bytes but got {0}.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) reader.TokenType));
  }

  public override bool CanConvert(Type objectType) => objectType == typeof (BsonObjectId);
}
