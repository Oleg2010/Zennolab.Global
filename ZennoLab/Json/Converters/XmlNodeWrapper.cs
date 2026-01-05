// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Converters.XmlNodeWrapper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml;

#nullable disable
namespace Global.ZennoLab.Json.Converters;

internal class XmlNodeWrapper : IXmlNode
{
  private readonly XmlNode _node;
  private IList<IXmlNode> _childNodes;

  public XmlNodeWrapper(XmlNode node) => this._node = node;

  public object WrappedNode => (object) this._node;

  public XmlNodeType NodeType => this._node.NodeType;

  public virtual string LocalName => this._node.LocalName;

  public IList<IXmlNode> ChildNodes
  {
    get
    {
      if (this._childNodes == null)
        this._childNodes = (IList<IXmlNode>) this._node.ChildNodes.Cast<XmlNode>().Select<XmlNode, IXmlNode>(new Func<XmlNode, IXmlNode>(XmlNodeWrapper.WrapNode)).ToList<IXmlNode>();
      return this._childNodes;
    }
  }

  internal static IXmlNode WrapNode(XmlNode node)
  {
    switch (node.NodeType)
    {
      case XmlNodeType.Element:
        return (IXmlNode) new XmlElementWrapper((XmlElement) node);
      case XmlNodeType.DocumentType:
        return (IXmlNode) new XmlDocumentTypeWrapper((XmlDocumentType) node);
      case XmlNodeType.XmlDeclaration:
        return (IXmlNode) new XmlDeclarationWrapper((XmlDeclaration) node);
      default:
        return (IXmlNode) new XmlNodeWrapper(node);
    }
  }

  public IList<IXmlNode> Attributes
  {
    get
    {
      return this._node.Attributes == null ? (IList<IXmlNode>) null : (IList<IXmlNode>) this._node.Attributes.Cast<XmlAttribute>().Select<XmlAttribute, IXmlNode>(new Func<XmlAttribute, IXmlNode>(XmlNodeWrapper.WrapNode)).ToList<IXmlNode>();
    }
  }

  public IXmlNode ParentNode
  {
    get
    {
      XmlNode node1 = this._node is XmlAttribute node2 ? (XmlNode) node2.OwnerElement : this._node.ParentNode;
      return node1 == null ? (IXmlNode) null : XmlNodeWrapper.WrapNode(node1);
    }
  }

  public string Value
  {
    get => this._node.Value;
    set => this._node.Value = value;
  }

  public IXmlNode AppendChild(IXmlNode newChild)
  {
    this._node.AppendChild(((XmlNodeWrapper) newChild)._node);
    this._childNodes = (IList<IXmlNode>) null;
    return newChild;
  }

  public string NamespaceUri => this._node.NamespaceURI;
}
