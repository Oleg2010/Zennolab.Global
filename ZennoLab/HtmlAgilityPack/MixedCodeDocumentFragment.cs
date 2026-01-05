// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.HtmlAgilityPack.MixedCodeDocumentFragment
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.Zennolab.HtmlAgilityPack;

public abstract class MixedCodeDocumentFragment
{
  internal MixedCodeDocument Doc;
  private string _fragmentText;
  internal int Index;
  internal int Length;
  private int _line;
  internal int Lineposition;
  internal MixedCodeDocumentFragmentType Type;

  internal MixedCodeDocumentFragment(MixedCodeDocument doc, MixedCodeDocumentFragmentType type)
  {
    this.Doc = doc;
    this.Type = type;
    switch (type)
    {
      case MixedCodeDocumentFragmentType.Code:
        this.Doc._codefragments.Append(this);
        break;
      case MixedCodeDocumentFragmentType.Text:
        this.Doc._textfragments.Append(this);
        break;
    }
    this.Doc._fragments.Append(this);
  }

  public string FragmentText
  {
    get
    {
      if (this._fragmentText == null)
        this._fragmentText = this.Doc._text.Substring(this.Index, this.Length);
      return this.FragmentText;
    }
    internal set => this._fragmentText = value;
  }

  public MixedCodeDocumentFragmentType FragmentType => this.Type;

  public int Line
  {
    get => this._line;
    internal set => this._line = value;
  }

  public int LinePosition => this.Lineposition;

  public int StreamPosition => this.Index;
}
