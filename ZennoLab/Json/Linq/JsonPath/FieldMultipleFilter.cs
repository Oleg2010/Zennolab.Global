// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Linq.JsonPath.FieldMultipleFilter
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Utilities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

#nullable disable
namespace Global.ZennoLab.Json.Linq.JsonPath;

internal class FieldMultipleFilter : PathFilter
{
  public List<string> Names { get; set; }

  public override IEnumerable<JToken> ExecuteFilter(
    IEnumerable<JToken> current,
    bool errorWhenNoMatch)
  {
    foreach (JToken jtoken1 in current)
    {
      if (jtoken1 is JObject o)
      {
        foreach (string name in this.Names)
        {
          JToken jtoken2 = o[name];
          if (jtoken2 != null)
            yield return jtoken2;
          if (errorWhenNoMatch)
            throw new JsonException("Property '{0}' does not exist on JObject.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) name));
        }
      }
      else if (errorWhenNoMatch)
        throw new JsonException("Properties {0} not valid on {1}.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) string.Join(", ", this.Names.Select<string, string>((Func<string, string>) (n => $"'{n}'")).ToArray<string>()), (object) jtoken1.GetType().Name));
      o = (JObject) null;
    }
  }
}
