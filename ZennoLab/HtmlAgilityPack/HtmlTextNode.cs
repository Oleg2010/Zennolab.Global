// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.HtmlAgilityPack.HtmlTextNode
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.Zennolab.HtmlAgilityPack;

public class HtmlTextNode : HtmlNode
{
  private string _text;

  internal HtmlTextNode(HtmlDocument ownerdocument, int index)
    : base(HtmlNodeType.Text, ownerdocument, index)
  {
  }

  public override string InnerHtml
  {
    get => this.OuterHtml;
    set => this._text = value;
  }

  public override string OuterHtml => this._text == null ? base.OuterHtml : this._text;

  public string Text
  {
    get => this._text == null ? base.OuterHtml : this._text;
    set => this._text = value;
  }
}
