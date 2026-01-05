// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Converters.XDeclarationWrapper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Xml;
using System.Xml.Linq;

#nullable disable
namespace Global.ZennoLab.Json.Converters;

internal class XDeclarationWrapper : XObjectWrapper, IXmlDeclaration, IXmlNode
{
  internal XDeclaration Declaration { get; private set; }

  public XDeclarationWrapper(XDeclaration declaration)
    : base((XObject) null)
  {
    this.Declaration = declaration;
  }

  public override XmlNodeType NodeType => XmlNodeType.XmlDeclaration;

  public string Version => this.Declaration.Version;

  public string Encoding
  {
    get => this.Declaration.Encoding;
    set => this.Declaration.Encoding = value;
  }

  public string Standalone
  {
    get => this.Declaration.Standalone;
    set => this.Declaration.Standalone = value;
  }
}
