// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Converters.XmlElementWrapper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Xml;

#nullable disable
namespace Global.ZennoLab.Json.Converters;

internal class XmlElementWrapper : XmlNodeWrapper, IXmlElement, IXmlNode
{
  private readonly XmlElement _element;

  public XmlElementWrapper(XmlElement element)
    : base((XmlNode) element)
  {
    this._element = element;
  }

  public void SetAttributeNode(IXmlNode attribute)
  {
    this._element.SetAttributeNode((XmlAttribute) ((XmlNodeWrapper) attribute).WrappedNode);
  }

  public string GetPrefixOfNamespace(string namespaceUri)
  {
    return this._element.GetPrefixOfNamespace(namespaceUri);
  }

  public bool IsEmpty => this._element.IsEmpty;
}
