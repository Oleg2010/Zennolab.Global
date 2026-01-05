// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Converters.XmlDeclarationWrapper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Xml;

#nullable disable
namespace Global.ZennoLab.Json.Converters;

internal class XmlDeclarationWrapper : XmlNodeWrapper, IXmlDeclaration, IXmlNode
{
  private readonly XmlDeclaration _declaration;

  public XmlDeclarationWrapper(XmlDeclaration declaration)
    : base((XmlNode) declaration)
  {
    this._declaration = declaration;
  }

  public string Version => this._declaration.Version;

  public string Encoding
  {
    get => this._declaration.Encoding;
    set => this._declaration.Encoding = value;
  }

  public string Standalone
  {
    get => this._declaration.Standalone;
    set => this._declaration.Standalone = value;
  }
}
