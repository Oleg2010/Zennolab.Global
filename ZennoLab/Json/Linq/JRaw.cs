// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Linq.JRaw
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Globalization;
using System.IO;

#nullable disable
namespace Global.ZennoLab.Json.Linq;

public class JRaw : JValue
{
  public JRaw(JRaw other)
    : base((JValue) other)
  {
  }

  public JRaw(object rawJson)
    : base(rawJson, JTokenType.Raw)
  {
  }

  public static JRaw Create(JsonReader reader)
  {
    using (StringWriter stringWriter = new StringWriter((IFormatProvider) CultureInfo.InvariantCulture))
    {
      using (JsonTextWriter jsonTextWriter = new JsonTextWriter((TextWriter) stringWriter))
      {
        jsonTextWriter.WriteToken(reader);
        return new JRaw((object) stringWriter.ToString());
      }
    }
  }

  internal override JToken CloneToken() => (JToken) new JRaw(this);
}
