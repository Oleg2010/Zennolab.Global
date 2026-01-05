// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Bson.BsonObject
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Collections;
using System.Collections.Generic;

#nullable disable
namespace Global.ZennoLab.Json.Bson;

internal class BsonObject : BsonToken, IEnumerable<BsonProperty>, IEnumerable
{
  private readonly List<BsonProperty> _children = new List<BsonProperty>();

  public void Add(string name, BsonToken token)
  {
    this._children.Add(new BsonProperty()
    {
      Name = new BsonString((object) name, false),
      Value = token
    });
    token.Parent = (BsonToken) this;
  }

  public override BsonType Type => BsonType.Object;

  public IEnumerator<BsonProperty> GetEnumerator()
  {
    return (IEnumerator<BsonProperty>) this._children.GetEnumerator();
  }

  IEnumerator IEnumerable.GetEnumerator() => (IEnumerator) this.GetEnumerator();
}
