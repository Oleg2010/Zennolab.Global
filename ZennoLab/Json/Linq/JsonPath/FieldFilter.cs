// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Linq.JsonPath.FieldFilter
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Utilities;
using System;
using System.Collections.Generic;
using System.Globalization;

#nullable disable
namespace Global.ZennoLab.Json.Linq.JsonPath;

internal class FieldFilter : PathFilter
{
  public string Name { get; set; }

  public override IEnumerable<JToken> ExecuteFilter(
    IEnumerable<JToken> current,
    bool errorWhenNoMatch)
  {
    foreach (JToken jtoken1 in current)
    {
      if (jtoken1 is JObject jobject)
      {
        if (this.Name != null)
        {
          JToken jtoken2 = jobject[this.Name];
          if (jtoken2 != null)
            yield return jtoken2;
          else if (errorWhenNoMatch)
            throw new JsonException("Property '{0}' does not exist on JObject.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) this.Name));
        }
        else
        {
          foreach (KeyValuePair<string, JToken> keyValuePair in jobject)
            yield return keyValuePair.Value;
        }
      }
      else if (errorWhenNoMatch)
        throw new JsonException("Property '{0}' not valid on {1}.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) (this.Name ?? "*"), (object) jtoken1.GetType().Name));
    }
  }
}
