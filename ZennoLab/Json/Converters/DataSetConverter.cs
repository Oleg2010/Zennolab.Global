// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Converters.DataSetConverter
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Serialization;
using System;
using System.Data;

#nullable disable
namespace Global.ZennoLab.Json.Converters;

public class DataSetConverter : JsonConverter
{
  public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
  {
    DataSet dataSet = (DataSet) value;
    DefaultContractResolver contractResolver = serializer.ContractResolver as DefaultContractResolver;
    DataTableConverter dataTableConverter = new DataTableConverter();
    writer.WriteStartObject();
    foreach (DataTable table in (InternalDataCollectionBase) dataSet.Tables)
    {
      writer.WritePropertyName(contractResolver != null ? contractResolver.GetResolvedPropertyName(table.TableName) : table.TableName);
      dataTableConverter.WriteJson(writer, (object) table, serializer);
    }
    writer.WriteEndObject();
  }

  public override object ReadJson(
    JsonReader reader,
    Type objectType,
    object existingValue,
    JsonSerializer serializer)
  {
    if (reader.TokenType == JsonToken.Null)
      return (object) null;
    DataSet dataSet = objectType == typeof (DataSet) ? new DataSet() : (DataSet) Activator.CreateInstance(objectType);
    DataTableConverter dataTableConverter = new DataTableConverter();
    reader.ReadAndAssert();
    while (reader.TokenType == JsonToken.PropertyName)
    {
      DataTable table1 = dataSet.Tables[(string) reader.Value];
      int num = table1 != null ? 1 : 0;
      DataTable table2 = (DataTable) dataTableConverter.ReadJson(reader, typeof (DataTable), (object) table1, serializer);
      if (num == 0)
        dataSet.Tables.Add(table2);
      reader.ReadAndAssert();
    }
    return (object) dataSet;
  }

  public override bool CanConvert(Type valueType) => typeof (DataSet).IsAssignableFrom(valueType);
}
