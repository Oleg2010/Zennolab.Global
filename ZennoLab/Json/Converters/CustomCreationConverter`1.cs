// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Converters.CustomCreationConverter`1
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.ZennoLab.Json.Converters;

public abstract class CustomCreationConverter<T> : JsonConverter
{
  public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
  {
    throw new NotSupportedException("CustomCreationConverter should only be used while deserializing.");
  }

  public override object ReadJson(
    JsonReader reader,
    Type objectType,
    object existingValue,
    JsonSerializer serializer)
  {
    if (reader.TokenType == JsonToken.Null)
      return (object) null;
    T target = this.Create(objectType);
    if ((object) target == null)
      throw new JsonSerializationException("No object created.");
    serializer.Populate(reader, (object) target);
    return (object) target;
  }

  public abstract T Create(Type objectType);

  public override bool CanConvert(Type objectType) => typeof (T).IsAssignableFrom(objectType);

  public override bool CanWrite => false;
}
