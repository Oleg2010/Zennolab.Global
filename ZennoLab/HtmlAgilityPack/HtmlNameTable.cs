// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.HtmlAgilityPack.HtmlNameTable
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Xml;

#nullable disable
namespace Global.Zennolab.HtmlAgilityPack;

internal class HtmlNameTable : XmlNameTable
{
  private NameTable _nametable = new NameTable();

  public override string Add(string array) => this._nametable.Add(array);

  public override string Add(char[] array, int offset, int length)
  {
    return this._nametable.Add(array, offset, length);
  }

  public override string Get(string array) => this._nametable.Get(array);

  public override string Get(char[] array, int offset, int length)
  {
    return this._nametable.Get(array, offset, length);
  }

  internal string GetOrAdd(string array) => this.Get(array) ?? this.Add(array);
}
