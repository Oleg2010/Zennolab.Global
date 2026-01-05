// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Converters.IXmlDocument
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.ZennoLab.Json.Converters;

internal interface IXmlDocument : IXmlNode
{
  IXmlNode CreateComment(string text);

  IXmlNode CreateTextNode(string text);

  IXmlNode CreateCDataSection(string data);

  IXmlNode CreateWhitespace(string text);

  IXmlNode CreateSignificantWhitespace(string text);

  IXmlNode CreateXmlDeclaration(string version, string encoding, string standalone);

  IXmlNode CreateXmlDocumentType(
    string name,
    string publicId,
    string systemId,
    string internalSubset);

  IXmlNode CreateProcessingInstruction(string target, string data);

  IXmlElement CreateElement(string elementName);

  IXmlElement CreateElement(string qualifiedName, string namespaceUri);

  IXmlNode CreateAttribute(string name, string value);

  IXmlNode CreateAttribute(string qualifiedName, string namespaceUri, string value);

  IXmlElement DocumentElement { get; }
}
