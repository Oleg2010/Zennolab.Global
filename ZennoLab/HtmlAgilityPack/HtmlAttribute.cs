// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.HtmlAgilityPack.HtmlAttribute
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Global.Zennolab.HtmlAgilityPack;

[DebuggerDisplay("Name: {OriginalName}, Value: {Value}")]
public class HtmlAttribute : IComparable
{
  private int _line;
  internal int _lineposition;
  internal string _name;
  internal int _namelength;
  internal int _namestartindex;
  internal HtmlDocument _ownerdocument;
  internal HtmlNode _ownernode;
  private AttributeValueQuote _quoteType = AttributeValueQuote.DoubleQuote;
  internal int _streamposition;
  internal string _value;
  internal int _valuelength;
  internal int _valuestartindex;

  internal HtmlAttribute(HtmlDocument ownerdocument) => this._ownerdocument = ownerdocument;

  public int Line
  {
    get => this._line;
    internal set => this._line = value;
  }

  public int LinePosition => this._lineposition;

  public string Name
  {
    get
    {
      if (this._name == null)
        this._name = this._ownerdocument.Text.Substring(this._namestartindex, this._namelength);
      return this._name.ToLower();
    }
    set
    {
      this._name = value ?? throw new ArgumentNullException(nameof (value));
      if (this._ownernode == null)
        return;
      this._ownernode.SetChanged();
    }
  }

  public string OriginalName => this._name;

  public HtmlDocument OwnerDocument => this._ownerdocument;

  public HtmlNode OwnerNode => this._ownernode;

  public AttributeValueQuote QuoteType
  {
    get => this._quoteType;
    set => this._quoteType = value;
  }

  public int StreamPosition => this._streamposition;

  public string Value
  {
    get
    {
      if (this._value == null)
        this._value = this._ownerdocument.Text.Substring(this._valuestartindex, this._valuelength);
      return this._value;
    }
    set
    {
      this._value = value;
      if (this._ownernode == null)
        return;
      this._ownernode.SetChanged();
    }
  }

  public string DeEntitizeValue => HtmlEntity.DeEntitize(this.Value);

  internal string XmlName => HtmlDocument.GetXmlName(this.Name);

  internal string XmlValue => this.Value;

  public string XPath
  {
    get => (this.OwnerNode == null ? "/" : this.OwnerNode.XPath + "/") + this.GetRelativeXpath();
  }

  public int CompareTo(object obj)
  {
    return obj is HtmlAttribute htmlAttribute ? this.Name.CompareTo(htmlAttribute.Name) : throw new ArgumentException(nameof (obj));
  }

  public HtmlAttribute Clone()
  {
    return new HtmlAttribute(this._ownerdocument)
    {
      Name = this.Name,
      Value = this.Value,
      QuoteType = this.QuoteType
    };
  }

  public void Remove() => this._ownernode.Attributes.Remove(this);

  private string GetRelativeXpath()
  {
    if (this.OwnerNode == null)
      return this.Name;
    int num = 1;
    foreach (HtmlAttribute attribute in (IEnumerable<HtmlAttribute>) this.OwnerNode.Attributes)
    {
      if (!(attribute.Name != this.Name))
      {
        if (attribute != this)
          ++num;
        else
          break;
      }
    }
    return $"@{this.Name}[{num.ToString()}]";
  }
}
