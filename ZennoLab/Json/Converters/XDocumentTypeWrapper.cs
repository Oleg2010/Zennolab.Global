// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Converters.XDocumentTypeWrapper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Xml.Linq;

#nullable disable
namespace Global.ZennoLab.Json.Converters;

internal class XDocumentTypeWrapper : XObjectWrapper, IXmlDocumentType, IXmlNode
{
  private readonly XDocumentType _documentType;

  public XDocumentTypeWrapper(XDocumentType documentType)
    : base((XObject) documentType)
  {
    this._documentType = documentType;
  }

  public string Name => this._documentType.Name;

  public string System => this._documentType.SystemId;

  public string Public => this._documentType.PublicId;

  public string InternalSubset => this._documentType.InternalSubset;

  public override string LocalName => "DOCTYPE";
}
