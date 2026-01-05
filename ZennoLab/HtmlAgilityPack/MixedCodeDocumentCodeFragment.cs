// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.HtmlAgilityPack.MixedCodeDocumentCodeFragment
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.Zennolab.HtmlAgilityPack;

public class MixedCodeDocumentCodeFragment : MixedCodeDocumentFragment
{
  private string _code;

  internal MixedCodeDocumentCodeFragment(MixedCodeDocument doc)
    : base(doc, MixedCodeDocumentFragmentType.Code)
  {
  }

  public string Code
  {
    get
    {
      if (this._code == null)
      {
        this._code = this.FragmentText.Substring(this.Doc.TokenCodeStart.Length, this.FragmentText.Length - this.Doc.TokenCodeEnd.Length - this.Doc.TokenCodeStart.Length - 1).Trim();
        if (this._code.StartsWith("="))
          this._code = this.Doc.TokenResponseWrite + this._code.Substring(1, this._code.Length - 1);
      }
      return this._code;
    }
    set => this._code = value;
  }
}
