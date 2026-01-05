// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Bson.BsonObjectId
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Utilities;
using System;

#nullable disable
namespace Global.ZennoLab.Json.Bson;

public class BsonObjectId
{
  public byte[] Value { get; private set; }

  public BsonObjectId(byte[] value)
  {
    ValidationUtils.ArgumentNotNull((object) value, nameof (value));
    this.Value = value.Length == 12 ? value : throw new ArgumentException("An ObjectId must be 12 bytes", nameof (value));
  }
}
