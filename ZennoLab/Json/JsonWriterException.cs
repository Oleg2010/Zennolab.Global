// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.JsonWriterException
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Runtime.Serialization;

#nullable disable
namespace Global.ZennoLab.Json;

[Serializable]
public class JsonWriterException : JsonException
{
  public string Path { get; private set; }

  public JsonWriterException()
  {
  }

  public JsonWriterException(string message)
    : base(message)
  {
  }

  public JsonWriterException(string message, Exception innerException)
    : base(message, innerException)
  {
  }

  public JsonWriterException(SerializationInfo info, StreamingContext context)
    : base(info, context)
  {
  }

  internal JsonWriterException(string message, Exception innerException, string path)
    : base(message, innerException)
  {
    this.Path = path;
  }

  internal static JsonWriterException Create(JsonWriter writer, string message, Exception ex)
  {
    return JsonWriterException.Create(writer.ContainerPath, message, ex);
  }

  internal static JsonWriterException Create(string path, string message, Exception ex)
  {
    message = JsonPosition.FormatMessage((IJsonLineInfo) null, path, message);
    return new JsonWriterException(message, ex, path);
  }
}
