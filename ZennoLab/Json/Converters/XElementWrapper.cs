// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Converters.XElementWrapper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

#nullable disable
namespace Global.ZennoLab.Json.Converters;

internal class XElementWrapper(XElement element) : XContainerWrapper((XContainer) element), IXmlElement, IXmlNode
{
  private XElement Element => (XElement) this.WrappedNode;

  public void SetAttributeNode(IXmlNode attribute)
  {
    this.Element.Add(((XObjectWrapper) attribute).WrappedNode);
  }

  public override IList<IXmlNode> Attributes
  {
    get
    {
      return (IList<IXmlNode>) this.Element.Attributes().Select<XAttribute, XAttributeWrapper>((Func<XAttribute, XAttributeWrapper>) (a => new XAttributeWrapper(a))).Cast<IXmlNode>().ToList<IXmlNode>();
    }
  }

  public override string Value
  {
    get => this.Element.Value;
    set => this.Element.Value = value;
  }

  public override string LocalName => this.Element.Name.LocalName;

  public override string NamespaceUri => this.Element.Name.NamespaceName;

  public string GetPrefixOfNamespace(string namespaceUri)
  {
    return this.Element.GetPrefixOfNamespace((XNamespace) namespaceUri);
  }

  public bool IsEmpty => this.Element.IsEmpty;
}
