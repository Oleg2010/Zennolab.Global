// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.HtmlAgilityPack.HtmlCommentNode
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.Zennolab.HtmlAgilityPack;

public class HtmlCommentNode : HtmlNode
{
  private string _comment;

  internal HtmlCommentNode(HtmlDocument ownerdocument, int index)
    : base(HtmlNodeType.Comment, ownerdocument, index)
  {
  }

  public string Comment
  {
    get => this._comment == null ? base.InnerHtml : this._comment;
    set => this._comment = value;
  }

  public override string InnerHtml
  {
    get => this._comment == null ? base.InnerHtml : this._comment;
    set => this._comment = value;
  }

  public override string OuterHtml
  {
    get => this._comment == null ? base.OuterHtml : $"<!--{this._comment}-->";
  }
}
