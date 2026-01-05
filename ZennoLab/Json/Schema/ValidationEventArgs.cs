// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Schema.ValidationEventArgs
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Utilities;
using System;

#nullable disable
namespace Global.ZennoLab.Json.Schema;

[Obsolete("JSON Schema validation has been moved to its own package. See http://www.newtonsoft.com/jsonschema for more details.")]
public class ValidationEventArgs : EventArgs
{
  private readonly JsonSchemaException _ex;

  internal ValidationEventArgs(JsonSchemaException ex)
  {
    ValidationUtils.ArgumentNotNull((object) ex, nameof (ex));
    this._ex = ex;
  }

  public JsonSchemaException Exception => this._ex;

  public string Path => this._ex.Path;

  public string Message => this._ex.Message;
}
