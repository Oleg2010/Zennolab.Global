// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Converters.IXmlNode
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Collections.Generic;
using System.Xml;

#nullable disable
namespace Global.ZennoLab.Json.Converters;

internal interface IXmlNode
{
  XmlNodeType NodeType { get; }

  string LocalName { get; }

  IList<IXmlNode> ChildNodes { get; }

  IList<IXmlNode> Attributes { get; }

  IXmlNode ParentNode { get; }

  string Value { get; set; }

  IXmlNode AppendChild(IXmlNode newChild);

  string NamespaceUri { get; }

  object WrappedNode { get; }
}
