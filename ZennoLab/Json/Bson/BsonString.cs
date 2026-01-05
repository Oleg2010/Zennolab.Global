// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Bson.BsonString
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.ZennoLab.Json.Bson;

internal class BsonString : BsonValue
{
  public int ByteCount { get; set; }

  public bool IncludeLength { get; set; }

  public BsonString(object value, bool includeLength)
    : base(value, BsonType.String)
  {
    this.IncludeLength = includeLength;
  }
}
