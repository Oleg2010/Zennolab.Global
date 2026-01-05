// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.JsonSerializationException
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Runtime.Serialization;

#nullable disable
namespace Global.ZennoLab.Json;

[Serializable]
public class JsonSerializationException : JsonException
{
  public JsonSerializationException()
  {
  }

  public JsonSerializationException(string message)
    : base(message)
  {
  }

  public JsonSerializationException(string message, Exception innerException)
    : base(message, innerException)
  {
  }

  public JsonSerializationException(SerializationInfo info, StreamingContext context)
    : base(info, context)
  {
  }

  internal static JsonSerializationException Create(JsonReader reader, string message)
  {
    return JsonSerializationException.Create(reader, message, (Exception) null);
  }

  internal static JsonSerializationException Create(
    JsonReader reader,
    string message,
    Exception ex)
  {
    return JsonSerializationException.Create(reader as IJsonLineInfo, reader.Path, message, ex);
  }

  internal static JsonSerializationException Create(
    IJsonLineInfo lineInfo,
    string path,
    string message,
    Exception ex)
  {
    message = JsonPosition.FormatMessage(lineInfo, path, message);
    return new JsonSerializationException(message, ex);
  }
}
