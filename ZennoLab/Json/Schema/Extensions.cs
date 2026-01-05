// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Schema.Extensions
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
public static class Extensions
{
  [Obsolete("JSON Schema validation has been moved to its own package. See http://www.newtonsoft.com/jsonschema for more details.")]
  public static bool IsValid(this JToken source, JsonSchema schema)
  {
    bool valid = true;
    source.Validate(schema, (ValidationEventHandler) ((sender, args) => valid = false));
    return valid;
  }

  [Obsolete("JSON Schema validation has been moved to its own package. See http://www.newtonsoft.com/jsonschema for more details.")]
  public static bool IsValid(
    this JToken source,
    JsonSchema schema,
    out IList<string> errorMessages)
  {
    IList<string> errors = (IList<string>) new List<string>();
    source.Validate(schema, (ValidationEventHandler) ((sender, args) => errors.Add(args.Message)));
    errorMessages = errors;
    return errorMessages.Count == 0;
  }

  [Obsolete("JSON Schema validation has been moved to its own package. See http://www.newtonsoft.com/jsonschema for more details.")]
  public static void Validate(this JToken source, JsonSchema schema)
  {
    source.Validate(schema, (ValidationEventHandler) null);
  }

  [Obsolete("JSON Schema validation has been moved to its own package. See http://www.newtonsoft.com/jsonschema for more details.")]
  public static void Validate(
    this JToken source,
    JsonSchema schema,
    ValidationEventHandler validationEventHandler)
  {
    ValidationUtils.ArgumentNotNull((object) source, nameof (source));
    ValidationUtils.ArgumentNotNull((object) schema, nameof (schema));
    using (JsonValidatingReader validatingReader = new JsonValidatingReader(source.CreateReader()))
    {
      validatingReader.Schema = schema;
      if (validationEventHandler != null)
        validatingReader.ValidationEventHandler += validationEventHandler;
      do
        ;
      while (validatingReader.Read());
    }
  }
}
