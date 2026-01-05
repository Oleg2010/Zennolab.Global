// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Converters.XmlNodeConverter
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Utilities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Numerics;
using System.Xml;
using System.Xml.Linq;

#nullable disable
namespace Global.ZennoLab.Json.Converters;

public class XmlNodeConverter : JsonConverter
{
  private const string TEXTNAME = "#text";
  private const string COMMENTNAME = "#comment";
  private const string CDATANAME = "#cdata-section";
  private const string WHITESPACENAME = "#whitespace";
  private const string SIGNIFICANTWHITESPACENAME = "#significant-whitespace";
  private const string DECLARATIONNAME = "?xml";
  private const string JSONNAMESPACEURI = "http://james.newtonking.com/projects/json";

  public string DeserializeRootElementName { get; set; }

  public bool WriteArrayAttribute { get; set; }

  public bool OmitRootObject { get; set; }

  public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
  {
    IXmlNode node = this.WrapXml(value);
    XmlNamespaceManager manager = new XmlNamespaceManager((XmlNameTable) new NameTable());
    this.PushParentNamespaces(node, manager);
    if (!this.OmitRootObject)
      writer.WriteStartObject();
    this.SerializeNode(writer, node, manager, !this.OmitRootObject);
    if (this.OmitRootObject)
      return;
    writer.WriteEndObject();
  }

  private IXmlNode WrapXml(object value)
  {
    switch (value)
    {
      case XObject node1:
        return XContainerWrapper.WrapNode(node1);
      case XmlNode node2:
        return XmlNodeWrapper.WrapNode(node2);
      default:
        throw new ArgumentException("Value must be an XML object.", nameof (value));
    }
  }

  private void PushParentNamespaces(IXmlNode node, XmlNamespaceManager manager)
  {
    List<IXmlNode> xmlNodeList = (List<IXmlNode>) null;
    IXmlNode xmlNode1 = node;
    while ((xmlNode1 = xmlNode1.ParentNode) != null)
    {
      if (xmlNode1.NodeType == XmlNodeType.Element)
      {
        if (xmlNodeList == null)
          xmlNodeList = new List<IXmlNode>();
        xmlNodeList.Add(xmlNode1);
      }
    }
    if (xmlNodeList == null)
      return;
    xmlNodeList.Reverse();
    foreach (IXmlNode xmlNode2 in xmlNodeList)
    {
      manager.PushScope();
      foreach (IXmlNode attribute in (IEnumerable<IXmlNode>) xmlNode2.Attributes)
      {
        if (attribute.NamespaceUri == "http://www.w3.org/2000/xmlns/" && attribute.LocalName != "xmlns")
          manager.AddNamespace(attribute.LocalName, attribute.Value);
      }
    }
  }

  private string ResolveFullName(IXmlNode node, XmlNamespaceManager manager)
  {
    string str = node.NamespaceUri == null || node.LocalName == "xmlns" && node.NamespaceUri == "http://www.w3.org/2000/xmlns/" ? (string) null : manager.LookupPrefix(node.NamespaceUri);
    return !string.IsNullOrEmpty(str) ? $"{str}:{XmlConvert.DecodeName(node.LocalName)}" : XmlConvert.DecodeName(node.LocalName);
  }

  private string GetPropertyName(IXmlNode node, XmlNamespaceManager manager)
  {
    switch (node.NodeType)
    {
      case XmlNodeType.Element:
        return node.NamespaceUri == "http://james.newtonking.com/projects/json" ? "$" + node.LocalName : this.ResolveFullName(node, manager);
      case XmlNodeType.Attribute:
        return node.NamespaceUri == "http://james.newtonking.com/projects/json" ? "$" + node.LocalName : "@" + this.ResolveFullName(node, manager);
      case XmlNodeType.Text:
        return "#text";
      case XmlNodeType.CDATA:
        return "#cdata-section";
      case XmlNodeType.ProcessingInstruction:
        return "?" + this.ResolveFullName(node, manager);
      case XmlNodeType.Comment:
        return "#comment";
      case XmlNodeType.DocumentType:
        return "!" + this.ResolveFullName(node, manager);
      case XmlNodeType.Whitespace:
        return "#whitespace";
      case XmlNodeType.SignificantWhitespace:
        return "#significant-whitespace";
      case XmlNodeType.XmlDeclaration:
        return "?xml";
      default:
        throw new JsonSerializationException("Unexpected XmlNodeType when getting node name: " + node.NodeType.ToString());
    }
  }

  private bool IsArray(IXmlNode node)
  {
    IList<IXmlNode> attributes = node.Attributes;
    IXmlNode xmlNode = attributes != null ? attributes.SingleOrDefault<IXmlNode>((Func<IXmlNode, bool>) (a => a.LocalName == "Array" && a.NamespaceUri == "http://james.newtonking.com/projects/json")) : (IXmlNode) null;
    return xmlNode != null && XmlConvert.ToBoolean(xmlNode.Value);
  }

  private void SerializeGroupedNodes(
    JsonWriter writer,
    IXmlNode node,
    XmlNamespaceManager manager,
    bool writePropertyName)
  {
    Dictionary<string, List<IXmlNode>> dictionary = new Dictionary<string, List<IXmlNode>>();
    for (int index = 0; index < node.ChildNodes.Count; ++index)
    {
      IXmlNode childNode = node.ChildNodes[index];
      string propertyName = this.GetPropertyName(childNode, manager);
      List<IXmlNode> xmlNodeList;
      if (!dictionary.TryGetValue(propertyName, out xmlNodeList))
      {
        xmlNodeList = new List<IXmlNode>();
        dictionary.Add(propertyName, xmlNodeList);
      }
      xmlNodeList.Add(childNode);
    }
    foreach (KeyValuePair<string, List<IXmlNode>> keyValuePair in dictionary)
    {
      List<IXmlNode> xmlNodeList = keyValuePair.Value;
      if (xmlNodeList.Count == 1 && !this.IsArray(xmlNodeList[0]))
      {
        this.SerializeNode(writer, xmlNodeList[0], manager, writePropertyName);
      }
      else
      {
        string key = keyValuePair.Key;
        if (writePropertyName)
          writer.WritePropertyName(key);
        writer.WriteStartArray();
        for (int index = 0; index < xmlNodeList.Count; ++index)
          this.SerializeNode(writer, xmlNodeList[index], manager, false);
        writer.WriteEndArray();
      }
    }
  }

  private void SerializeNode(
    JsonWriter writer,
    IXmlNode node,
    XmlNamespaceManager manager,
    bool writePropertyName)
  {
    switch (node.NodeType)
    {
      case XmlNodeType.Element:
        if (this.IsArray(node) && node.ChildNodes.All<IXmlNode>((Func<IXmlNode, bool>) (n => n.LocalName == node.LocalName)) && node.ChildNodes.Count > 0)
        {
          this.SerializeGroupedNodes(writer, node, manager, false);
          break;
        }
        manager.PushScope();
        foreach (IXmlNode attribute in (IEnumerable<IXmlNode>) node.Attributes)
        {
          if (attribute.NamespaceUri == "http://www.w3.org/2000/xmlns/")
          {
            string prefix = attribute.LocalName != "xmlns" ? XmlConvert.DecodeName(attribute.LocalName) : string.Empty;
            string uri = attribute.Value;
            manager.AddNamespace(prefix, uri);
          }
        }
        if (writePropertyName)
          writer.WritePropertyName(this.GetPropertyName(node, manager));
        if (!this.ValueAttributes((IEnumerable<IXmlNode>) node.Attributes).Any<IXmlNode>() && node.ChildNodes.Count == 1 && node.ChildNodes[0].NodeType == XmlNodeType.Text)
          writer.WriteValue(node.ChildNodes[0].Value);
        else if (node.ChildNodes.Count == 0 && CollectionUtils.IsNullOrEmpty<IXmlNode>((ICollection<IXmlNode>) node.Attributes))
        {
          if (((IXmlElement) node).IsEmpty)
            writer.WriteNull();
          else
            writer.WriteValue(string.Empty);
        }
        else
        {
          writer.WriteStartObject();
          for (int index = 0; index < node.Attributes.Count; ++index)
            this.SerializeNode(writer, node.Attributes[index], manager, true);
          this.SerializeGroupedNodes(writer, node, manager, true);
          writer.WriteEndObject();
        }
        manager.PopScope();
        break;
      case XmlNodeType.Attribute:
      case XmlNodeType.Text:
      case XmlNodeType.CDATA:
      case XmlNodeType.ProcessingInstruction:
      case XmlNodeType.Whitespace:
      case XmlNodeType.SignificantWhitespace:
        if (node.NamespaceUri == "http://www.w3.org/2000/xmlns/" && node.Value == "http://james.newtonking.com/projects/json" || node.NamespaceUri == "http://james.newtonking.com/projects/json" && node.LocalName == "Array")
          break;
        if (writePropertyName)
          writer.WritePropertyName(this.GetPropertyName(node, manager));
        writer.WriteValue(node.Value);
        break;
      case XmlNodeType.Comment:
        if (!writePropertyName)
          break;
        writer.WriteComment(node.Value);
        break;
      case XmlNodeType.Document:
      case XmlNodeType.DocumentFragment:
        this.SerializeGroupedNodes(writer, node, manager, writePropertyName);
        break;
      case XmlNodeType.DocumentType:
        IXmlDocumentType xmlDocumentType = (IXmlDocumentType) node;
        writer.WritePropertyName(this.GetPropertyName(node, manager));
        writer.WriteStartObject();
        if (!string.IsNullOrEmpty(xmlDocumentType.Name))
        {
          writer.WritePropertyName("@name");
          writer.WriteValue(xmlDocumentType.Name);
        }
        if (!string.IsNullOrEmpty(xmlDocumentType.Public))
        {
          writer.WritePropertyName("@public");
          writer.WriteValue(xmlDocumentType.Public);
        }
        if (!string.IsNullOrEmpty(xmlDocumentType.System))
        {
          writer.WritePropertyName("@system");
          writer.WriteValue(xmlDocumentType.System);
        }
        if (!string.IsNullOrEmpty(xmlDocumentType.InternalSubset))
        {
          writer.WritePropertyName("@internalSubset");
          writer.WriteValue(xmlDocumentType.InternalSubset);
        }
        writer.WriteEndObject();
        break;
      case XmlNodeType.XmlDeclaration:
        IXmlDeclaration xmlDeclaration = (IXmlDeclaration) node;
        writer.WritePropertyName(this.GetPropertyName(node, manager));
        writer.WriteStartObject();
        if (!string.IsNullOrEmpty(xmlDeclaration.Version))
        {
          writer.WritePropertyName("@version");
          writer.WriteValue(xmlDeclaration.Version);
        }
        if (!string.IsNullOrEmpty(xmlDeclaration.Encoding))
        {
          writer.WritePropertyName("@encoding");
          writer.WriteValue(xmlDeclaration.Encoding);
        }
        if (!string.IsNullOrEmpty(xmlDeclaration.Standalone))
        {
          writer.WritePropertyName("@standalone");
          writer.WriteValue(xmlDeclaration.Standalone);
        }
        writer.WriteEndObject();
        break;
      default:
        throw new JsonSerializationException("Unexpected XmlNodeType when serializing nodes: " + node.NodeType.ToString());
    }
  }

  public override object ReadJson(
    JsonReader reader,
    Type objectType,
    object existingValue,
    JsonSerializer serializer)
  {
    if (reader.TokenType == JsonToken.Null)
      return (object) null;
    XmlNamespaceManager manager = new XmlNamespaceManager((XmlNameTable) new NameTable());
    IXmlDocument document = (IXmlDocument) null;
    IXmlNode currentNode = (IXmlNode) null;
    if (typeof (XObject).IsAssignableFrom(objectType))
    {
      if (objectType != typeof (XDocument) && objectType != typeof (XElement))
        throw new JsonSerializationException("XmlNodeConverter only supports deserializing XDocument or XElement.");
      document = (IXmlDocument) new XDocumentWrapper(new XDocument());
      currentNode = (IXmlNode) document;
    }
    if (typeof (XmlNode).IsAssignableFrom(objectType))
    {
      if (objectType != typeof (XmlDocument))
        throw new JsonSerializationException("XmlNodeConverter only supports deserializing XmlDocuments");
      document = (IXmlDocument) new XmlDocumentWrapper(new XmlDocument()
      {
        XmlResolver = (XmlResolver) null
      });
      currentNode = (IXmlNode) document;
    }
    if (document == null || currentNode == null)
      throw new JsonSerializationException("Unexpected type when converting XML: " + objectType?.ToString());
    if (reader.TokenType != JsonToken.StartObject)
      throw new JsonSerializationException("XmlNodeConverter can only convert JSON that begins with an object.");
    if (!string.IsNullOrEmpty(this.DeserializeRootElementName))
    {
      this.ReadElement(reader, document, currentNode, this.DeserializeRootElementName, manager);
    }
    else
    {
      reader.Read();
      this.DeserializeNode(reader, document, manager, currentNode);
    }
    if (!(objectType == typeof (XElement)))
      return document.WrappedNode;
    XElement wrappedNode = (XElement) document.DocumentElement.WrappedNode;
    wrappedNode.Remove();
    return (object) wrappedNode;
  }

  private void DeserializeValue(
    JsonReader reader,
    IXmlDocument document,
    XmlNamespaceManager manager,
    string propertyName,
    IXmlNode currentNode)
  {
    switch (propertyName)
    {
      case "#text":
        currentNode.AppendChild(document.CreateTextNode(reader.Value.ToString()));
        break;
      case "#cdata-section":
        currentNode.AppendChild(document.CreateCDataSection(reader.Value.ToString()));
        break;
      case "#whitespace":
        currentNode.AppendChild(document.CreateWhitespace(reader.Value.ToString()));
        break;
      case "#significant-whitespace":
        currentNode.AppendChild(document.CreateSignificantWhitespace(reader.Value.ToString()));
        break;
      default:
        if (!string.IsNullOrEmpty(propertyName) && propertyName[0] == '?')
        {
          this.CreateInstruction(reader, document, currentNode, propertyName);
          break;
        }
        if (string.Equals(propertyName, "!DOCTYPE", StringComparison.OrdinalIgnoreCase))
        {
          this.CreateDocumentType(reader, document, currentNode);
          break;
        }
        if (reader.TokenType == JsonToken.StartArray)
        {
          this.ReadArrayElements(reader, document, propertyName, currentNode, manager);
          break;
        }
        this.ReadElement(reader, document, currentNode, propertyName, manager);
        break;
    }
  }

  private void ReadElement(
    JsonReader reader,
    IXmlDocument document,
    IXmlNode currentNode,
    string propertyName,
    XmlNamespaceManager manager)
  {
    if (string.IsNullOrEmpty(propertyName))
      throw JsonSerializationException.Create(reader, "XmlNodeConverter cannot convert JSON with an empty property name to XML.");
    Dictionary<string, string> attributeNameValues = this.ReadAttributeElements(reader, manager);
    string prefix1 = MiscellaneousUtils.GetPrefix(propertyName);
    if (propertyName.StartsWith('@'))
    {
      string str = propertyName.Substring(1);
      string prefix2 = MiscellaneousUtils.GetPrefix(str);
      XmlNodeConverter.AddAttribute(reader, document, currentNode, str, manager, prefix2);
    }
    else if (propertyName.StartsWith('$'))
    {
      if (propertyName == "$values")
      {
        propertyName = propertyName.Substring(1);
        string elementPrefix = manager.LookupPrefix("http://james.newtonking.com/projects/json");
        this.CreateElement(reader, document, currentNode, propertyName, manager, elementPrefix, attributeNameValues);
      }
      else
      {
        string attributeName = propertyName.Substring(1);
        string attributePrefix = manager.LookupPrefix("http://james.newtonking.com/projects/json");
        XmlNodeConverter.AddAttribute(reader, document, currentNode, attributeName, manager, attributePrefix);
      }
    }
    else
      this.CreateElement(reader, document, currentNode, propertyName, manager, prefix1, attributeNameValues);
  }

  private void CreateElement(
    JsonReader reader,
    IXmlDocument document,
    IXmlNode currentNode,
    string elementName,
    XmlNamespaceManager manager,
    string elementPrefix,
    Dictionary<string, string> attributeNameValues)
  {
    IXmlElement element = this.CreateElement(elementName, document, elementPrefix, manager);
    currentNode.AppendChild((IXmlNode) element);
    foreach (KeyValuePair<string, string> attributeNameValue in attributeNameValues)
    {
      string str = XmlConvert.EncodeName(attributeNameValue.Key);
      string prefix = MiscellaneousUtils.GetPrefix(attributeNameValue.Key);
      IXmlNode attribute = !string.IsNullOrEmpty(prefix) ? document.CreateAttribute(str, manager.LookupNamespace(prefix) ?? string.Empty, attributeNameValue.Value) : document.CreateAttribute(str, attributeNameValue.Value);
      element.SetAttributeNode(attribute);
    }
    if (reader.TokenType == JsonToken.String || reader.TokenType == JsonToken.Integer || reader.TokenType == JsonToken.Float || reader.TokenType == JsonToken.Boolean || reader.TokenType == JsonToken.Date)
    {
      string xmlValue = this.ConvertTokenToXmlValue(reader);
      if (xmlValue == null)
        return;
      element.AppendChild(document.CreateTextNode(xmlValue));
    }
    else
    {
      if (reader.TokenType == JsonToken.Null)
        return;
      if (reader.TokenType != JsonToken.EndObject)
      {
        manager.PushScope();
        this.DeserializeNode(reader, document, manager, (IXmlNode) element);
        manager.PopScope();
      }
      manager.RemoveNamespace(string.Empty, manager.DefaultNamespace);
    }
  }

  private static void AddAttribute(
    JsonReader reader,
    IXmlDocument document,
    IXmlNode currentNode,
    string attributeName,
    XmlNamespaceManager manager,
    string attributePrefix)
  {
    string str1 = XmlConvert.EncodeName(attributeName);
    string str2 = reader.Value.ToString();
    IXmlNode attribute = !string.IsNullOrEmpty(attributePrefix) ? document.CreateAttribute(str1, manager.LookupNamespace(attributePrefix), str2) : document.CreateAttribute(str1, str2);
    ((IXmlElement) currentNode).SetAttributeNode(attribute);
  }

  private string ConvertTokenToXmlValue(JsonReader reader)
  {
    if (reader.TokenType == JsonToken.String)
      return reader.Value?.ToString();
    if (reader.TokenType == JsonToken.Integer)
      return reader.Value is BigInteger bigInteger ? bigInteger.ToString((IFormatProvider) CultureInfo.InvariantCulture) : XmlConvert.ToString(Convert.ToInt64(reader.Value, (IFormatProvider) CultureInfo.InvariantCulture));
    if (reader.TokenType == JsonToken.Float)
    {
      if (reader.Value is Decimal num1)
        return XmlConvert.ToString(num1);
      return reader.Value is float num2 ? XmlConvert.ToString(num2) : XmlConvert.ToString(Convert.ToDouble(reader.Value, (IFormatProvider) CultureInfo.InvariantCulture));
    }
    if (reader.TokenType == JsonToken.Boolean)
      return XmlConvert.ToString(Convert.ToBoolean(reader.Value, (IFormatProvider) CultureInfo.InvariantCulture));
    if (reader.TokenType == JsonToken.Date)
    {
      if (reader.Value is DateTimeOffset dateTimeOffset)
        return XmlConvert.ToString(dateTimeOffset);
      DateTime dateTime = Convert.ToDateTime(reader.Value, (IFormatProvider) CultureInfo.InvariantCulture);
      return XmlConvert.ToString(dateTime, DateTimeUtils.ToSerializationMode(dateTime.Kind));
    }
    if (reader.TokenType == JsonToken.Null)
      return (string) null;
    throw JsonSerializationException.Create(reader, "Cannot get an XML string value from token type '{0}'.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) reader.TokenType));
  }

  private void ReadArrayElements(
    JsonReader reader,
    IXmlDocument document,
    string propertyName,
    IXmlNode currentNode,
    XmlNamespaceManager manager)
  {
    string prefix = MiscellaneousUtils.GetPrefix(propertyName);
    IXmlElement element = this.CreateElement(propertyName, document, prefix, manager);
    currentNode.AppendChild((IXmlNode) element);
    int num = 0;
    while (reader.Read() && reader.TokenType != JsonToken.EndArray)
    {
      this.DeserializeValue(reader, document, manager, propertyName, (IXmlNode) element);
      ++num;
    }
    if (this.WriteArrayAttribute)
      this.AddJsonArrayAttribute(element, document);
    if (num != 1 || !this.WriteArrayAttribute)
      return;
    this.AddJsonArrayAttribute(element.ChildNodes.OfType<IXmlElement>().Single<IXmlElement>((Func<IXmlElement, bool>) (n => n.LocalName == propertyName)), document);
  }

  private void AddJsonArrayAttribute(IXmlElement element, IXmlDocument document)
  {
    element.SetAttributeNode(document.CreateAttribute("json:Array", "http://james.newtonking.com/projects/json", "true"));
    if (!(element is XElementWrapper) || element.GetPrefixOfNamespace("http://james.newtonking.com/projects/json") != null)
      return;
    element.SetAttributeNode(document.CreateAttribute("xmlns:json", "http://www.w3.org/2000/xmlns/", "http://james.newtonking.com/projects/json"));
  }

  private Dictionary<string, string> ReadAttributeElements(
    JsonReader reader,
    XmlNamespaceManager manager)
  {
    Dictionary<string, string> dictionary = new Dictionary<string, string>();
    bool flag1 = false;
    bool flag2 = false;
    if (reader.TokenType != JsonToken.String && reader.TokenType != JsonToken.Null && reader.TokenType != JsonToken.Boolean && reader.TokenType != JsonToken.Integer && reader.TokenType != JsonToken.Float && reader.TokenType != JsonToken.Date && reader.TokenType != JsonToken.StartConstructor)
    {
      while (!flag1 && !flag2 && reader.Read())
      {
        switch (reader.TokenType)
        {
          case JsonToken.PropertyName:
            string str1 = reader.Value.ToString();
            if (!string.IsNullOrEmpty(str1))
            {
              switch (str1[0])
              {
                case '$':
                  string prefix1 = manager.LookupPrefix("http://james.newtonking.com/projects/json");
                  if (prefix1 == null)
                  {
                    int? nullable1 = new int?();
                    int? nullable2;
                    while (true)
                    {
                      XmlNamespaceManager namespaceManager = manager;
                      nullable2 = nullable1;
                      string prefix2 = "json" + nullable2.ToString();
                      if (namespaceManager.LookupNamespace(prefix2) != null)
                        nullable1 = new int?(nullable1.GetValueOrDefault() + 1);
                      else
                        break;
                    }
                    nullable2 = nullable1;
                    prefix1 = "json" + nullable2.ToString();
                    dictionary.Add("xmlns:" + prefix1, "http://james.newtonking.com/projects/json");
                    manager.AddNamespace(prefix1, "http://james.newtonking.com/projects/json");
                  }
                  if (str1 == "$values")
                  {
                    flag1 = true;
                    continue;
                  }
                  string str2 = str1.Substring(1);
                  reader.Read();
                  if (!JsonTokenUtils.IsPrimitiveToken(reader.TokenType))
                    throw JsonSerializationException.Create(reader, "Unexpected JsonToken: " + reader.TokenType.ToString());
                  string str3 = reader.Value?.ToString();
                  dictionary.Add($"{prefix1}:{str2}", str3);
                  continue;
                case '@':
                  string str4 = str1.Substring(1);
                  reader.Read();
                  string xmlValue = this.ConvertTokenToXmlValue(reader);
                  dictionary.Add(str4, xmlValue);
                  string prefix3;
                  if (this.IsNamespaceAttribute(str4, out prefix3))
                  {
                    manager.AddNamespace(prefix3, xmlValue);
                    continue;
                  }
                  continue;
                default:
                  flag1 = true;
                  continue;
              }
            }
            else
            {
              flag1 = true;
              continue;
            }
          case JsonToken.Comment:
            flag2 = true;
            continue;
          case JsonToken.EndObject:
            flag2 = true;
            continue;
          default:
            throw JsonSerializationException.Create(reader, "Unexpected JsonToken: " + reader.TokenType.ToString());
        }
      }
    }
    return dictionary;
  }

  private void CreateInstruction(
    JsonReader reader,
    IXmlDocument document,
    IXmlNode currentNode,
    string propertyName)
  {
    if (propertyName == "?xml")
    {
      string version = (string) null;
      string encoding = (string) null;
      string standalone = (string) null;
      while (reader.Read() && reader.TokenType != JsonToken.EndObject)
      {
        switch (reader.Value.ToString())
        {
          case "@version":
            reader.Read();
            version = reader.Value.ToString();
            continue;
          case "@encoding":
            reader.Read();
            encoding = reader.Value.ToString();
            continue;
          case "@standalone":
            reader.Read();
            standalone = reader.Value.ToString();
            continue;
          default:
            throw JsonSerializationException.Create(reader, "Unexpected property name encountered while deserializing XmlDeclaration: " + reader.Value?.ToString());
        }
      }
      IXmlNode xmlDeclaration = document.CreateXmlDeclaration(version, encoding, standalone);
      currentNode.AppendChild(xmlDeclaration);
    }
    else
    {
      IXmlNode processingInstruction = document.CreateProcessingInstruction(propertyName.Substring(1), reader.Value.ToString());
      currentNode.AppendChild(processingInstruction);
    }
  }

  private void CreateDocumentType(JsonReader reader, IXmlDocument document, IXmlNode currentNode)
  {
    string name = (string) null;
    string publicId = (string) null;
    string systemId = (string) null;
    string internalSubset = (string) null;
    while (reader.Read() && reader.TokenType != JsonToken.EndObject)
    {
      switch (reader.Value.ToString())
      {
        case "@name":
          reader.Read();
          name = reader.Value.ToString();
          continue;
        case "@public":
          reader.Read();
          publicId = reader.Value.ToString();
          continue;
        case "@system":
          reader.Read();
          systemId = reader.Value.ToString();
          continue;
        case "@internalSubset":
          reader.Read();
          internalSubset = reader.Value.ToString();
          continue;
        default:
          throw JsonSerializationException.Create(reader, "Unexpected property name encountered while deserializing XmlDeclaration: " + reader.Value?.ToString());
      }
    }
    IXmlNode xmlDocumentType = document.CreateXmlDocumentType(name, publicId, systemId, internalSubset);
    currentNode.AppendChild(xmlDocumentType);
  }

  private IXmlElement CreateElement(
    string elementName,
    IXmlDocument document,
    string elementPrefix,
    XmlNamespaceManager manager)
  {
    string str = XmlConvert.EncodeName(elementName);
    string namespaceUri = string.IsNullOrEmpty(elementPrefix) ? manager.DefaultNamespace : manager.LookupNamespace(elementPrefix);
    return string.IsNullOrEmpty(namespaceUri) ? document.CreateElement(str) : document.CreateElement(str, namespaceUri);
  }

  private void DeserializeNode(
    JsonReader reader,
    IXmlDocument document,
    XmlNamespaceManager manager,
    IXmlNode currentNode)
  {
    do
    {
      switch (reader.TokenType)
      {
        case JsonToken.StartConstructor:
          string propertyName1 = reader.Value.ToString();
          while (reader.Read() && reader.TokenType != JsonToken.EndConstructor)
            this.DeserializeValue(reader, document, manager, propertyName1, currentNode);
          break;
        case JsonToken.PropertyName:
          if (currentNode.NodeType == XmlNodeType.Document && document.DocumentElement != null)
            throw JsonSerializationException.Create(reader, "JSON root object has multiple properties. The root object must have a single property in order to create a valid XML document. Consider specifing a DeserializeRootElementName.");
          string propertyName = reader.Value.ToString();
          reader.Read();
          if (reader.TokenType == JsonToken.StartArray)
          {
            int num = 0;
            while (reader.Read() && reader.TokenType != JsonToken.EndArray)
            {
              this.DeserializeValue(reader, document, manager, propertyName, currentNode);
              ++num;
            }
            if (num == 1 && this.WriteArrayAttribute)
            {
              this.AddJsonArrayAttribute(currentNode.ChildNodes.OfType<IXmlElement>().Single<IXmlElement>((Func<IXmlElement, bool>) (n => n.LocalName == propertyName)), document);
              break;
            }
            break;
          }
          this.DeserializeValue(reader, document, manager, propertyName, currentNode);
          break;
        case JsonToken.Comment:
          currentNode.AppendChild(document.CreateComment((string) reader.Value));
          break;
        case JsonToken.EndObject:
        case JsonToken.EndArray:
          return;
        default:
          throw JsonSerializationException.Create(reader, "Unexpected JsonToken when deserializing node: " + reader.TokenType.ToString());
      }
    }
    while (reader.TokenType == JsonToken.PropertyName || reader.Read());
  }

  private bool IsNamespaceAttribute(string attributeName, out string prefix)
  {
    if (attributeName.StartsWith("xmlns", StringComparison.Ordinal))
    {
      if (attributeName.Length == 5)
      {
        prefix = string.Empty;
        return true;
      }
      if (attributeName[5] == ':')
      {
        prefix = attributeName.Substring(6, attributeName.Length - 6);
        return true;
      }
    }
    prefix = (string) null;
    return false;
  }

  private IEnumerable<IXmlNode> ValueAttributes(IEnumerable<IXmlNode> c)
  {
    return c.Where<IXmlNode>((Func<IXmlNode, bool>) (a => a.NamespaceUri != "http://james.newtonking.com/projects/json"));
  }

  public override bool CanConvert(Type valueType)
  {
    return typeof (XObject).IsAssignableFrom(valueType) || typeof (XmlNode).IsAssignableFrom(valueType);
  }
}
