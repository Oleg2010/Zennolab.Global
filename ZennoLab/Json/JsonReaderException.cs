// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.JsonReaderException
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Runtime.Serialization;

#nullable disable
namespace Global.ZennoLab.Json;

[Serializable]
public class JsonReaderException : JsonException
{
  public int LineNumber { get; private set; }

  public int LinePosition { get; private set; }

  public string Path { get; private set; }

  public JsonReaderException()
  {
  }

  public JsonReaderException(string message)
    : base(message)
  {
  }

  public JsonReaderException(string message, Exception innerException)
    : base(message, innerException)
  {
  }

  public JsonReaderException(SerializationInfo info, StreamingContext context)
    : base(info, context)
  {
  }

  internal JsonReaderException(
    string message,
    Exception innerException,
    string path,
    int lineNumber,
    int linePosition)
    : base(message, innerException)
  {
    this.Path = path;
    this.LineNumber = lineNumber;
    this.LinePosition = linePosition;
  }

  internal static JsonReaderException Create(JsonReader reader, string message)
  {
    return JsonReaderException.Create(reader, message, (Exception) null);
  }

  internal static JsonReaderException Create(JsonReader reader, string message, Exception ex)
  {
    return JsonReaderException.Create(reader as IJsonLineInfo, reader.Path, message, ex);
  }

  internal static JsonReaderException Create(
    IJsonLineInfo lineInfo,
    string path,
    string message,
    Exception ex)
  {
    message = JsonPosition.FormatMessage(lineInfo, path, message);
    int lineNumber;
    int linePosition;
    if (lineInfo != null && lineInfo.HasLineInfo())
    {
      lineNumber = lineInfo.LineNumber;
      linePosition = lineInfo.LinePosition;
    }
    else
    {
      lineNumber = 0;
      linePosition = 0;
    }
    return new JsonReaderException(message, ex, path, lineNumber, linePosition);
  }
}
