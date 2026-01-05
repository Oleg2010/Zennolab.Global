// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.JsonConverter
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Schema;
using System;

#nullable disable
namespace Global.ZennoLab.Json;

public abstract class JsonConverter
{
  public abstract void WriteJson(JsonWriter writer, object value, JsonSerializer serializer);

  public abstract object ReadJson(
    JsonReader reader,
    Type objectType,
    object existingValue,
    JsonSerializer serializer);

  public abstract bool CanConvert(Type objectType);

  [Obsolete("JSON Schema validation has been moved to its own package. It is strongly recommended that you do not override GetSchema() in your own converter. It is not used by Json.NET and will be removed at some point in the future. Converter's that override GetSchema() will stop working when it is removed.")]
  public virtual JsonSchema GetSchema() => (JsonSchema) null;

  public virtual bool CanRead => true;

  public virtual bool CanWrite => true;
}
