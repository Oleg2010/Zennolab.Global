// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Converters.XAttributeWrapper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Xml.Linq;

#nullable disable
namespace Global.ZennoLab.Json.Converters;

internal class XAttributeWrapper(XAttribute attribute) : XObjectWrapper((XObject) attribute)
{
  private XAttribute Attribute => (XAttribute) this.WrappedNode;

  public override string Value
  {
    get => this.Attribute.Value;
    set => this.Attribute.Value = value;
  }

  public override string LocalName => this.Attribute.Name.LocalName;

  public override string NamespaceUri => this.Attribute.Name.NamespaceName;

  public override IXmlNode ParentNode
  {
    get
    {
      return this.Attribute.Parent == null ? (IXmlNode) null : XContainerWrapper.WrapNode((XObject) this.Attribute.Parent);
    }
  }
}
