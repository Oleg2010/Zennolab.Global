// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Bson.BsonValue
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.ZennoLab.Json.Bson;

internal class BsonValue : BsonToken
{
  private readonly object _value;
  private readonly BsonType _type;

  public BsonValue(object value, BsonType type)
  {
    this._value = value;
    this._type = type;
  }

  public object Value => this._value;

  public override BsonType Type => this._type;
}
