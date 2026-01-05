// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Schema.JsonSchemaNode
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

#nullable disable
namespace Global.ZennoLab.Json.Schema;

[Obsolete("JSON Schema validation has been moved to its own package. See http://www.newtonsoft.com/jsonschema for more details.")]
internal class JsonSchemaNode
{
  public string Id { get; private set; }

  public ReadOnlyCollection<JsonSchema> Schemas { get; private set; }

  public Dictionary<string, JsonSchemaNode> Properties { get; private set; }

  public Dictionary<string, JsonSchemaNode> PatternProperties { get; private set; }

  public List<JsonSchemaNode> Items { get; private set; }

  public JsonSchemaNode AdditionalProperties { get; set; }

  public JsonSchemaNode AdditionalItems { get; set; }

  public JsonSchemaNode(JsonSchema schema)
  {
    this.Schemas = new ReadOnlyCollection<JsonSchema>((IList<JsonSchema>) new JsonSchema[1]
    {
      schema
    });
    this.Properties = new Dictionary<string, JsonSchemaNode>();
    this.PatternProperties = new Dictionary<string, JsonSchemaNode>();
    this.Items = new List<JsonSchemaNode>();
    this.Id = JsonSchemaNode.GetId((IEnumerable<JsonSchema>) this.Schemas);
  }

  private JsonSchemaNode(JsonSchemaNode source, JsonSchema schema)
  {
    this.Schemas = new ReadOnlyCollection<JsonSchema>((IList<JsonSchema>) source.Schemas.Union<JsonSchema>((IEnumerable<JsonSchema>) new JsonSchema[1]
    {
      schema
    }).ToList<JsonSchema>());
    this.Properties = new Dictionary<string, JsonSchemaNode>((IDictionary<string, JsonSchemaNode>) source.Properties);
    this.PatternProperties = new Dictionary<string, JsonSchemaNode>((IDictionary<string, JsonSchemaNode>) source.PatternProperties);
    this.Items = new List<JsonSchemaNode>((IEnumerable<JsonSchemaNode>) source.Items);
    this.AdditionalProperties = source.AdditionalProperties;
    this.AdditionalItems = source.AdditionalItems;
    this.Id = JsonSchemaNode.GetId((IEnumerable<JsonSchema>) this.Schemas);
  }

  public JsonSchemaNode Combine(JsonSchema schema) => new JsonSchemaNode(this, schema);

  public static string GetId(IEnumerable<JsonSchema> schemata)
  {
    return string.Join("-", schemata.Select<JsonSchema, string>((Func<JsonSchema, string>) (s => s.InternalId)).OrderBy<string, string>((Func<string, string>) (id => id), (IComparer<string>) StringComparer.Ordinal).ToArray<string>());
  }
}
