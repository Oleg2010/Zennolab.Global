// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Bson.BsonType
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.ZennoLab.Json.Bson;

internal enum BsonType : sbyte
{
  MinKey = -1, // 0xFF
  Number = 1,
  String = 2,
  Object = 3,
  Array = 4,
  Binary = 5,
  Undefined = 6,
  Oid = 7,
  Boolean = 8,
  Date = 9,
  Null = 10, // 0x0A
  Regex = 11, // 0x0B
  Reference = 12, // 0x0C
  Code = 13, // 0x0D
  Symbol = 14, // 0x0E
  CodeWScope = 15, // 0x0F
  Integer = 16, // 0x10
  TimeStamp = 17, // 0x11
  Long = 18, // 0x12
  MaxKey = 127, // 0x7F
}
