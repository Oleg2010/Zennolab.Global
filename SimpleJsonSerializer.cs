// Decompiled with JetBrains decompiler
// Type: Global.SimpleJsonSerializer
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json;
using Global.ZennoLab.Json.Converters;
using System.IO;
using System.Text;

#nullable disable
namespace Global;

public static class SimpleJsonSerializer
{
  public static string Serialize<T>(T data)
  {
    StringBuilder sb = new StringBuilder();
    using (JsonTextWriter jsonTextWriter = new JsonTextWriter((TextWriter) new StringWriter(sb)))
    {
      JsonSerializer jsonSerializer = new JsonSerializer();
      jsonSerializer.Converters.Add((JsonConverter) new JavaScriptDateTimeConverter());
      jsonSerializer.NullValueHandling = NullValueHandling.Ignore;
      jsonSerializer.TypeNameHandling = TypeNameHandling.Auto;
      jsonSerializer.Formatting = Formatting.Indented;
      jsonSerializer.Serialize((JsonWriter) jsonTextWriter, (object) data, typeof (T));
    }
    return sb.ToString();
  }

  public static T Deserialize<T>(string data)
  {
    JsonSerializerSettings settings = new JsonSerializerSettings()
    {
      TypeNameHandling = TypeNameHandling.Auto,
      NullValueHandling = NullValueHandling.Ignore
    };
    settings.Converters.Add((JsonConverter) new JavaScriptDateTimeConverter());
    return JsonConvert.DeserializeObject<T>(data, settings);
  }
}
