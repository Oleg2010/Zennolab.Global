// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Bson.BsonArray
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Collections;
using System.Collections.Generic;

#nullable disable
namespace Global.ZennoLab.Json.Bson;

internal class BsonArray : BsonToken, IEnumerable<BsonToken>, IEnumerable
{
  private readonly List<BsonToken> _children = new List<BsonToken>();

  public void Add(BsonToken token)
  {
    this._children.Add(token);
    token.Parent = (BsonToken) this;
  }

  public override BsonType Type => BsonType.Array;

  public IEnumerator<BsonToken> GetEnumerator()
  {
    return (IEnumerator<BsonToken>) this._children.GetEnumerator();
  }

  IEnumerator IEnumerable.GetEnumerator() => (IEnumerator) this.GetEnumerator();
}
