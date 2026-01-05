// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Bson.BsonToken
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.ZennoLab.Json.Bson;

internal abstract class BsonToken
{
  public abstract BsonType Type { get; }

  public BsonToken Parent { get; set; }

  public int CalculatedSize { get; set; }
}
