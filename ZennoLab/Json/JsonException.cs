// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.JsonException
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Runtime.Serialization;

#nullable disable
namespace Global.ZennoLab.Json;

[Serializable]
public class JsonException : Exception
{
  public JsonException()
  {
  }

  public JsonException(string message)
    : base(message)
  {
  }

  public JsonException(string message, Exception innerException)
    : base(message, innerException)
  {
  }

  public JsonException(SerializationInfo info, StreamingContext context)
    : base(info, context)
  {
  }

  internal static JsonException Create(IJsonLineInfo lineInfo, string path, string message)
  {
    message = JsonPosition.FormatMessage(lineInfo, path, message);
    return new JsonException(message);
  }
}
