// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Schema.JsonSchemaModel
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Linq;
using Global.ZennoLab.Json.Utilities;
using System;
using System.Collections.Generic;

#nullable disable
namespace Global.ZennoLab.Json.Schema;

[Obsolete("JSON Schema validation has been moved to its own package. See http://www.newtonsoft.com/jsonschema for more details.")]
internal class JsonSchemaModel
{
  public bool Required { get; set; }

  public JsonSchemaType Type { get; set; }

  public int? MinimumLength { get; set; }

  public int? MaximumLength { get; set; }

  public double? DivisibleBy { get; set; }

  public double? Minimum { get; set; }

  public double? Maximum { get; set; }

  public bool ExclusiveMinimum { get; set; }

  public bool ExclusiveMaximum { get; set; }

  public int? MinimumItems { get; set; }

  public int? MaximumItems { get; set; }

  public IList<string> Patterns { get; set; }

  public IList<JsonSchemaModel> Items { get; set; }

  public IDictionary<string, JsonSchemaModel> Properties { get; set; }

  public IDictionary<string, JsonSchemaModel> PatternProperties { get; set; }

  public JsonSchemaModel AdditionalProperties { get; set; }

  public JsonSchemaModel AdditionalItems { get; set; }

  public bool PositionalItemsValidation { get; set; }

  public bool AllowAdditionalProperties { get; set; }

  public bool AllowAdditionalItems { get; set; }

  public bool UniqueItems { get; set; }

  public IList<JToken> Enum { get; set; }

  public JsonSchemaType Disallow { get; set; }

  public JsonSchemaModel()
  {
    this.Type = JsonSchemaType.Any;
    this.AllowAdditionalProperties = true;
    this.AllowAdditionalItems = true;
    this.Required = false;
  }

  public static JsonSchemaModel Create(IList<JsonSchema> schemata)
  {
    JsonSchemaModel model = new JsonSchemaModel();
    foreach (JsonSchema schema in (IEnumerable<JsonSchema>) schemata)
      JsonSchemaModel.Combine(model, schema);
    return model;
  }

  private static void Combine(JsonSchemaModel model, JsonSchema schema)
  {
    JsonSchemaModel jsonSchemaModel1 = model;
    bool? nullable;
    int num1;
    if (!model.Required)
    {
      nullable = schema.Required;
      num1 = nullable.GetValueOrDefault() ? 1 : 0;
    }
    else
      num1 = 1;
    jsonSchemaModel1.Required = num1 != 0;
    model.Type &= schema.Type ?? JsonSchemaType.Any;
    model.MinimumLength = MathUtils.Max(model.MinimumLength, schema.MinimumLength);
    model.MaximumLength = MathUtils.Min(model.MaximumLength, schema.MaximumLength);
    model.DivisibleBy = MathUtils.Max(model.DivisibleBy, schema.DivisibleBy);
    model.Minimum = MathUtils.Max(model.Minimum, schema.Minimum);
    model.Maximum = MathUtils.Max(model.Maximum, schema.Maximum);
    JsonSchemaModel jsonSchemaModel2 = model;
    int num2;
    if (!model.ExclusiveMinimum)
    {
      nullable = schema.ExclusiveMinimum;
      num2 = nullable.GetValueOrDefault() ? 1 : 0;
    }
    else
      num2 = 1;
    jsonSchemaModel2.ExclusiveMinimum = num2 != 0;
    JsonSchemaModel jsonSchemaModel3 = model;
    int num3;
    if (!model.ExclusiveMaximum)
    {
      nullable = schema.ExclusiveMaximum;
      num3 = nullable.GetValueOrDefault() ? 1 : 0;
    }
    else
      num3 = 1;
    jsonSchemaModel3.ExclusiveMaximum = num3 != 0;
    model.MinimumItems = MathUtils.Max(model.MinimumItems, schema.MinimumItems);
    model.MaximumItems = MathUtils.Min(model.MaximumItems, schema.MaximumItems);
    model.PositionalItemsValidation = model.PositionalItemsValidation || schema.PositionalItemsValidation;
    model.AllowAdditionalProperties = model.AllowAdditionalProperties && schema.AllowAdditionalProperties;
    model.AllowAdditionalItems = model.AllowAdditionalItems && schema.AllowAdditionalItems;
    model.UniqueItems = model.UniqueItems || schema.UniqueItems;
    if (schema.Enum != null)
    {
      if (model.Enum == null)
        model.Enum = (IList<JToken>) new List<JToken>();
      model.Enum.AddRangeDistinct<JToken>((IEnumerable<JToken>) schema.Enum, (IEqualityComparer<JToken>) JToken.EqualityComparer);
    }
    model.Disallow |= schema.Disallow.GetValueOrDefault();
    if (schema.Pattern == null)
      return;
    if (model.Patterns == null)
      model.Patterns = (IList<string>) new List<string>();
    model.Patterns.AddDistinct<string>(schema.Pattern);
  }
}
