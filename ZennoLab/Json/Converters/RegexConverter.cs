// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Converters.RegexConverter
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Bson;
using Global.ZennoLab.Json.Serialization;
using System;
using System.Text.RegularExpressions;

#nullable disable
namespace Global.ZennoLab.Json.Converters;

public class RegexConverter : JsonConverter
{
  private const string PATTERNNAME = "Pattern";
  private const string OPTIONSNAME = "Options";

  public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
  {
    Regex regex = (Regex) value;
    if (writer is BsonWriter writer1)
      this.WriteBson(writer1, regex);
    else
      this.WriteJson(writer, regex, serializer);
  }

  private bool HasFlag(RegexOptions options, RegexOptions flag) => (options & flag) == flag;

  private void WriteBson(BsonWriter writer, Regex regex)
  {
    string str = (string) null;
    if (this.HasFlag(regex.Options, RegexOptions.IgnoreCase))
      str += "i";
    if (this.HasFlag(regex.Options, RegexOptions.Multiline))
      str += "m";
    if (this.HasFlag(regex.Options, RegexOptions.Singleline))
      str += "s";
    string options = str + "u";
    if (this.HasFlag(regex.Options, RegexOptions.ExplicitCapture))
      options += "x";
    writer.WriteRegex(regex.ToString(), options);
  }

  private void WriteJson(JsonWriter writer, Regex regex, JsonSerializer serializer)
  {
    DefaultContractResolver contractResolver = serializer.ContractResolver as DefaultContractResolver;
    writer.WriteStartObject();
    writer.WritePropertyName(contractResolver != null ? contractResolver.GetResolvedPropertyName("Pattern") : "Pattern");
    writer.WriteValue(regex.ToString());
    writer.WritePropertyName(contractResolver != null ? contractResolver.GetResolvedPropertyName("Options") : "Options");
    serializer.Serialize(writer, (object) regex.Options);
    writer.WriteEndObject();
  }

  public override object ReadJson(
    JsonReader reader,
    Type objectType,
    object existingValue,
    JsonSerializer serializer)
  {
    if (reader.TokenType == JsonToken.StartObject)
      return (object) this.ReadRegexObject(reader, serializer);
    return reader.TokenType == JsonToken.String ? this.ReadRegexString(reader) : throw JsonSerializationException.Create(reader, "Unexpected token when reading Regex.");
  }

  private object ReadRegexString(JsonReader reader)
  {
    string str1 = (string) reader.Value;
    int num = str1.LastIndexOf('/');
    string pattern = str1.Substring(1, num - 1);
    string str2 = str1.Substring(num + 1);
    RegexOptions options = RegexOptions.None;
    foreach (char ch in str2)
    {
      switch (ch)
      {
        case 'i':
          options |= RegexOptions.IgnoreCase;
          break;
        case 'm':
          options |= RegexOptions.Multiline;
          break;
        case 's':
          options |= RegexOptions.Singleline;
          break;
        case 'x':
          options |= RegexOptions.ExplicitCapture;
          break;
      }
    }
    return (object) new Regex(pattern, options);
  }

  private Regex ReadRegexObject(JsonReader reader, JsonSerializer serializer)
  {
    string pattern = (string) null;
    RegexOptions? nullable = new RegexOptions?();
    while (reader.Read())
    {
      switch (reader.TokenType)
      {
        case JsonToken.PropertyName:
          string a = reader.Value.ToString();
          if (!reader.Read())
            throw JsonSerializationException.Create(reader, "Unexpected end when reading Regex.");
          if (string.Equals(a, "Pattern", StringComparison.OrdinalIgnoreCase))
          {
            pattern = (string) reader.Value;
            continue;
          }
          if (string.Equals(a, "Options", StringComparison.OrdinalIgnoreCase))
          {
            nullable = new RegexOptions?(serializer.Deserialize<RegexOptions>(reader));
            continue;
          }
          reader.Skip();
          continue;
        case JsonToken.EndObject:
          return pattern != null ? new Regex(pattern, nullable.GetValueOrDefault()) : throw JsonSerializationException.Create(reader, "Error deserializing Regex. No pattern found.");
        default:
          continue;
      }
    }
    throw JsonSerializationException.Create(reader, "Unexpected end when reading Regex.");
  }

  public override bool CanConvert(Type objectType) => objectType == typeof (Regex);
}
