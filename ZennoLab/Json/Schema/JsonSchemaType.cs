// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Schema.JsonSchemaType
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.ZennoLab.Json.Schema;

[Flags]
[Obsolete("JSON Schema validation has been moved to its own package. See http://www.newtonsoft.com/jsonschema for more details.")]
public enum JsonSchemaType
{
  None = 0,
  String = 1,
  Float = 2,
  Integer = 4,
  Boolean = 8,
  Object = 16, // 0x00000010
  Array = 32, // 0x00000020
  Null = 64, // 0x00000040
  Any = Null | Array | Object | Boolean | Integer | Float | String, // 0x0000007F
}
