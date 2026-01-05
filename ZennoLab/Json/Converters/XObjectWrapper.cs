// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Converters.XObjectWrapper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Linq;

#nullable disable
namespace Global.ZennoLab.Json.Converters;

internal class XObjectWrapper : IXmlNode
{
  private readonly XObject _xmlObject;

  public XObjectWrapper(XObject xmlObject) => this._xmlObject = xmlObject;

  public object WrappedNode => (object) this._xmlObject;

  public virtual XmlNodeType NodeType => this._xmlObject.NodeType;

  public virtual string LocalName => (string) null;

  public virtual IList<IXmlNode> ChildNodes => (IList<IXmlNode>) new List<IXmlNode>();

  public virtual IList<IXmlNode> Attributes => (IList<IXmlNode>) null;

  public virtual IXmlNode ParentNode => (IXmlNode) null;

  public virtual string Value
  {
    get => (string) null;
    set => throw new InvalidOperationException();
  }

  public virtual IXmlNode AppendChild(IXmlNode newChild) => throw new InvalidOperationException();

  public virtual string NamespaceUri => (string) null;
}
