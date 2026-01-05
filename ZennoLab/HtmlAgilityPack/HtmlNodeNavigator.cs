// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.HtmlAgilityPack.HtmlNodeNavigator
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.XPath;

#nullable disable
namespace Global.Zennolab.HtmlAgilityPack;

public class HtmlNodeNavigator : XPathNavigator
{
  private int _attindex;
  private HtmlNode _currentnode;
  private readonly HtmlDocument _doc = new HtmlDocument();
  private readonly HtmlNameTable _nametable = new HtmlNameTable();
  internal bool Trace;

  internal HtmlNodeNavigator() => this.Reset();

  internal HtmlNodeNavigator(HtmlDocument doc, HtmlNode currentNode)
  {
    if (currentNode == null)
      throw new ArgumentNullException(nameof (currentNode));
    if (currentNode.OwnerDocument != doc)
      throw new ArgumentException(HtmlDocument.HtmlExceptionRefNotChild);
    this.InternalTrace((object) null);
    this._doc = doc;
    this.Reset();
    this._currentnode = currentNode;
  }

  private HtmlNodeNavigator(HtmlNodeNavigator nav)
  {
    if (nav == null)
      throw new ArgumentNullException(nameof (nav));
    this.InternalTrace((object) null);
    this._doc = nav._doc;
    this._currentnode = nav._currentnode;
    this._attindex = nav._attindex;
    this._nametable = nav._nametable;
  }

  public HtmlNodeNavigator(Stream stream)
  {
    this._doc.Load(stream);
    this.Reset();
  }

  public HtmlNodeNavigator(Stream stream, bool detectEncodingFromByteOrderMarks)
  {
    this._doc.Load(stream, detectEncodingFromByteOrderMarks);
    this.Reset();
  }

  public HtmlNodeNavigator(Stream stream, Encoding encoding)
  {
    this._doc.Load(stream, encoding);
    this.Reset();
  }

  public HtmlNodeNavigator(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks)
  {
    this._doc.Load(stream, encoding, detectEncodingFromByteOrderMarks);
    this.Reset();
  }

  public HtmlNodeNavigator(
    Stream stream,
    Encoding encoding,
    bool detectEncodingFromByteOrderMarks,
    int buffersize)
  {
    this._doc.Load(stream, encoding, detectEncodingFromByteOrderMarks, buffersize);
    this.Reset();
  }

  public HtmlNodeNavigator(TextReader reader)
  {
    this._doc.Load(reader);
    this.Reset();
  }

  public HtmlNodeNavigator(string path)
  {
    this._doc.Load(path);
    this.Reset();
  }

  public HtmlNodeNavigator(string path, bool detectEncodingFromByteOrderMarks)
  {
    this._doc.Load(path, detectEncodingFromByteOrderMarks);
    this.Reset();
  }

  public HtmlNodeNavigator(string path, Encoding encoding)
  {
    this._doc.Load(path, encoding);
    this.Reset();
  }

  public HtmlNodeNavigator(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks)
  {
    this._doc.Load(path, encoding, detectEncodingFromByteOrderMarks);
    this.Reset();
  }

  public HtmlNodeNavigator(
    string path,
    Encoding encoding,
    bool detectEncodingFromByteOrderMarks,
    int buffersize)
  {
    this._doc.Load(path, encoding, detectEncodingFromByteOrderMarks, buffersize);
    this.Reset();
  }

  public override string BaseURI
  {
    get
    {
      this.InternalTrace((object) ">");
      return this._nametable.GetOrAdd(string.Empty);
    }
  }

  public HtmlDocument CurrentDocument => this._doc;

  public HtmlNode CurrentNode => this._currentnode;

  public override bool HasAttributes
  {
    get
    {
      this.InternalTrace((object) (">" + (this._currentnode.Attributes.Count > 0).ToString()));
      return this._currentnode.Attributes.Count > 0;
    }
  }

  public override bool HasChildren
  {
    get
    {
      this.InternalTrace((object) (">" + (this._currentnode.ChildNodes.Count > 0).ToString()));
      return this._currentnode.ChildNodes.Count > 0;
    }
  }

  public override bool IsEmptyElement
  {
    get
    {
      this.InternalTrace((object) (">" + (!this.HasChildren).ToString()));
      return !this.HasChildren;
    }
  }

  public override string LocalName
  {
    get
    {
      if (this._attindex != -1)
      {
        this.InternalTrace((object) ("att>" + this._currentnode.Attributes[this._attindex].Name));
        return this._nametable.GetOrAdd(this._currentnode.Attributes[this._attindex].Name);
      }
      this.InternalTrace((object) ("node>" + this._currentnode.Name));
      return this._nametable.GetOrAdd(this._currentnode.Name);
    }
  }

  public override string Name
  {
    get
    {
      this.InternalTrace((object) (">" + this._currentnode.Name));
      return this._nametable.GetOrAdd(this._currentnode.Name);
    }
  }

  public override string NamespaceURI
  {
    get
    {
      this.InternalTrace((object) ">");
      return this._nametable.GetOrAdd(string.Empty);
    }
  }

  public override XmlNameTable NameTable
  {
    get
    {
      this.InternalTrace((object) null);
      return (XmlNameTable) this._nametable;
    }
  }

  public override XPathNodeType NodeType
  {
    get
    {
      switch (this._currentnode.NodeType)
      {
        case HtmlNodeType.Document:
          this.InternalTrace((object) (">" + XPathNodeType.Root.ToString()));
          return XPathNodeType.Root;
        case HtmlNodeType.Element:
          if (this._attindex != -1)
          {
            this.InternalTrace((object) (">" + XPathNodeType.Attribute.ToString()));
            return XPathNodeType.Attribute;
          }
          this.InternalTrace((object) (">" + XPathNodeType.Element.ToString()));
          return XPathNodeType.Element;
        case HtmlNodeType.Comment:
          this.InternalTrace((object) (">" + XPathNodeType.Comment.ToString()));
          return XPathNodeType.Comment;
        case HtmlNodeType.Text:
          this.InternalTrace((object) (">" + XPathNodeType.Text.ToString()));
          return XPathNodeType.Text;
        default:
          throw new NotImplementedException("Internal error: Unhandled HtmlNodeType: " + this._currentnode.NodeType.ToString());
      }
    }
  }

  public override string Prefix
  {
    get
    {
      this.InternalTrace((object) null);
      return this._nametable.GetOrAdd(string.Empty);
    }
  }

  public override string Value
  {
    get
    {
      this.InternalTrace((object) ("nt=" + this._currentnode.NodeType.ToString()));
      switch (this._currentnode.NodeType)
      {
        case HtmlNodeType.Document:
          this.InternalTrace((object) ">");
          return "";
        case HtmlNodeType.Element:
          if (this._attindex == -1)
            return this._currentnode.InnerText;
          this.InternalTrace((object) (">" + this._currentnode.Attributes[this._attindex].Value));
          return this._currentnode.Attributes[this._attindex].Value;
        case HtmlNodeType.Comment:
          this.InternalTrace((object) (">" + ((HtmlCommentNode) this._currentnode).Comment));
          return ((HtmlCommentNode) this._currentnode).Comment;
        case HtmlNodeType.Text:
          this.InternalTrace((object) (">" + ((HtmlTextNode) this._currentnode).Text));
          return ((HtmlTextNode) this._currentnode).Text;
        default:
          throw new NotImplementedException("Internal error: Unhandled HtmlNodeType: " + this._currentnode.NodeType.ToString());
      }
    }
  }

  public override string XmlLang
  {
    get
    {
      this.InternalTrace((object) null);
      return this._nametable.GetOrAdd(string.Empty);
    }
  }

  public override XPathNavigator Clone()
  {
    this.InternalTrace((object) null);
    return (XPathNavigator) new HtmlNodeNavigator(this);
  }

  public override string GetAttribute(string localName, string namespaceURI)
  {
    this.InternalTrace((object) $"localName={localName}, namespaceURI={namespaceURI}");
    HtmlAttribute attribute = this._currentnode.Attributes[localName];
    if (attribute == null)
    {
      this.InternalTrace((object) ">null");
      return (string) null;
    }
    this.InternalTrace((object) (">" + attribute.Value));
    return attribute.Value;
  }

  public override string GetNamespace(string name)
  {
    this.InternalTrace((object) ("name=" + name));
    return string.Empty;
  }

  public override bool IsSamePosition(XPathNavigator other)
  {
    if (!(other is HtmlNodeNavigator htmlNodeNavigator))
    {
      this.InternalTrace((object) ">false");
      return false;
    }
    this.InternalTrace((object) (">" + (htmlNodeNavigator._currentnode == this._currentnode).ToString()));
    return htmlNodeNavigator._currentnode == this._currentnode;
  }

  public override bool MoveTo(XPathNavigator other)
  {
    if (!(other is HtmlNodeNavigator htmlNodeNavigator))
    {
      this.InternalTrace((object) ">false (nav is not an HtmlNodeNavigator)");
      return false;
    }
    this.InternalTrace((object) $"moveto oid={htmlNodeNavigator.GetHashCode().ToString()}, n:{htmlNodeNavigator._currentnode.Name}, a:{htmlNodeNavigator._attindex.ToString()}");
    if (htmlNodeNavigator._doc == this._doc)
    {
      this._currentnode = htmlNodeNavigator._currentnode;
      this._attindex = htmlNodeNavigator._attindex;
      this.InternalTrace((object) ">true");
      return true;
    }
    this.InternalTrace((object) ">false (???)");
    return false;
  }

  public override bool MoveToAttribute(string localName, string namespaceURI)
  {
    this.InternalTrace((object) $"localName={localName}, namespaceURI={namespaceURI}");
    int attributeIndex = this._currentnode.Attributes.GetAttributeIndex(localName);
    if (attributeIndex == -1)
    {
      this.InternalTrace((object) ">false");
      return false;
    }
    this._attindex = attributeIndex;
    this.InternalTrace((object) ">true");
    return true;
  }

  public override bool MoveToFirst()
  {
    if (this._currentnode.ParentNode == null)
    {
      this.InternalTrace((object) ">false");
      return false;
    }
    if (this._currentnode.ParentNode.FirstChild == null)
    {
      this.InternalTrace((object) ">false");
      return false;
    }
    this._currentnode = this._currentnode.ParentNode.FirstChild;
    this.InternalTrace((object) ">true");
    return true;
  }

  public override bool MoveToFirstAttribute()
  {
    if (!this.HasAttributes)
    {
      this.InternalTrace((object) ">false");
      return false;
    }
    this._attindex = 0;
    this.InternalTrace((object) ">true");
    return true;
  }

  public override bool MoveToFirstChild()
  {
    if (!this._currentnode.HasChildNodes)
    {
      this.InternalTrace((object) ">false");
      return false;
    }
    this._currentnode = this._currentnode.ChildNodes[0];
    this.InternalTrace((object) ">true");
    return true;
  }

  public override bool MoveToFirstNamespace(XPathNamespaceScope scope)
  {
    this.InternalTrace((object) null);
    return false;
  }

  public override bool MoveToId(string id)
  {
    this.InternalTrace((object) ("id=" + id));
    HtmlNode elementbyId = this._doc.GetElementbyId(id);
    if (elementbyId == null)
    {
      this.InternalTrace((object) ">false");
      return false;
    }
    this._currentnode = elementbyId;
    this.InternalTrace((object) ">true");
    return true;
  }

  public override bool MoveToNamespace(string name)
  {
    this.InternalTrace((object) ("name=" + name));
    return false;
  }

  public override bool MoveToNext()
  {
    if (this._currentnode.NextSibling == null)
    {
      this.InternalTrace((object) ">false");
      return false;
    }
    this.InternalTrace((object) ("_c=" + this._currentnode.CloneNode(false).OuterHtml));
    this.InternalTrace((object) ("_n=" + this._currentnode.NextSibling.CloneNode(false).OuterHtml));
    this._currentnode = this._currentnode.NextSibling;
    this.InternalTrace((object) ">true");
    return true;
  }

  public override bool MoveToNextAttribute()
  {
    this.InternalTrace((object) null);
    if (this._attindex >= this._currentnode.Attributes.Count - 1)
    {
      this.InternalTrace((object) ">false");
      return false;
    }
    ++this._attindex;
    this.InternalTrace((object) ">true");
    return true;
  }

  public override bool MoveToNextNamespace(XPathNamespaceScope scope)
  {
    this.InternalTrace((object) null);
    return false;
  }

  public override bool MoveToParent()
  {
    if (this._currentnode.ParentNode == null)
    {
      this.InternalTrace((object) ">false");
      return false;
    }
    this._currentnode = this._currentnode.ParentNode;
    this.InternalTrace((object) ">true");
    return true;
  }

  public override bool MoveToPrevious()
  {
    if (this._currentnode.PreviousSibling == null)
    {
      this.InternalTrace((object) ">false");
      return false;
    }
    this._currentnode = this._currentnode.PreviousSibling;
    this.InternalTrace((object) ">true");
    return true;
  }

  public override void MoveToRoot()
  {
    this._currentnode = this._doc.DocumentNode;
    this.InternalTrace((object) null);
  }

  [Conditional("TRACE")]
  internal void InternalTrace(object traceValue)
  {
    if (!this.Trace)
      return;
    string name = new StackFrame(1).GetMethod().Name;
    string str1 = this._currentnode == null ? "(null)" : this._currentnode.Name;
    string str2;
    if (this._currentnode == null)
    {
      str2 = "(null)";
    }
    else
    {
      switch (this._currentnode.NodeType)
      {
        case HtmlNodeType.Document:
          str2 = "";
          break;
        case HtmlNodeType.Comment:
          str2 = ((HtmlCommentNode) this._currentnode).Comment;
          break;
        case HtmlNodeType.Text:
          str2 = ((HtmlTextNode) this._currentnode).Text;
          break;
        default:
          str2 = this._currentnode.CloneNode(false).OuterHtml;
          break;
      }
    }
    Global.Zennolab.HtmlAgilityPack.Trace.WriteLine($"oid={this.GetHashCode()},n={str1},a={this._attindex},v={str2},{traceValue}", "N!" + name);
  }

  private void Reset()
  {
    this.InternalTrace((object) null);
    this._currentnode = this._doc.DocumentNode;
    this._attindex = -1;
  }
}
