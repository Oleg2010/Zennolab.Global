// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Schema.JsonSchemaException
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Runtime.Serialization;

#nullable disable
namespace Global.ZennoLab.Json.Schema;

[Obsolete("JSON Schema validation has been moved to its own package. See http://www.newtonsoft.com/jsonschema for more details.")]
[Serializable]
public class JsonSchemaException : JsonException
{
  public int LineNumber { get; private set; }

  public int LinePosition { get; private set; }

  public string Path { get; private set; }

  public JsonSchemaException()
  {
  }

  public JsonSchemaException(string message)
    : base(message)
  {
  }

  public JsonSchemaException(string message, Exception innerException)
    : base(message, innerException)
  {
  }

  public JsonSchemaException(SerializationInfo info, StreamingContext context)
    : base(info, context)
  {
  }

  internal JsonSchemaException(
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
}
