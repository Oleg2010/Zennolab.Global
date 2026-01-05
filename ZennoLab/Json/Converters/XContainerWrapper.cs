// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Converters.XContainerWrapper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

#nullable disable
namespace Global.ZennoLab.Json.Converters;

internal class XContainerWrapper(XContainer container) : XObjectWrapper((XObject) container)
{
  private IList<IXmlNode> _childNodes;

  private XContainer Container => (XContainer) this.WrappedNode;

  public override IList<IXmlNode> ChildNodes
  {
    get
    {
      if (this._childNodes == null)
        this._childNodes = (IList<IXmlNode>) this.Container.Nodes().Select<XNode, IXmlNode>(new Func<XNode, IXmlNode>(XContainerWrapper.WrapNode)).ToList<IXmlNode>();
      return this._childNodes;
    }
  }

  public override IXmlNode ParentNode
  {
    get
    {
      return this.Container.Parent == null ? (IXmlNode) null : XContainerWrapper.WrapNode((XObject) this.Container.Parent);
    }
  }

  internal static IXmlNode WrapNode(XObject node)
  {
    switch (node)
    {
      case XDocument document:
        return (IXmlNode) new XDocumentWrapper(document);
      case XElement element:
        return (IXmlNode) new XElementWrapper(element);
      case XContainer container:
        return (IXmlNode) new XContainerWrapper(container);
      case XProcessingInstruction processingInstruction:
        return (IXmlNode) new XProcessingInstructionWrapper(processingInstruction);
      case XText text1:
        return (IXmlNode) new XTextWrapper(text1);
      case XComment text2:
        return (IXmlNode) new XCommentWrapper(text2);
      case XAttribute attribute:
        return (IXmlNode) new XAttributeWrapper(attribute);
      case XDocumentType documentType:
        return (IXmlNode) new XDocumentTypeWrapper(documentType);
      default:
        return (IXmlNode) new XObjectWrapper(node);
    }
  }

  public override IXmlNode AppendChild(IXmlNode newChild)
  {
    this.Container.Add(newChild.WrappedNode);
    this._childNodes = (IList<IXmlNode>) null;
    return newChild;
  }
}
