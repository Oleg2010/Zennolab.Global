// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Linq.JsonPath.ArrayIndexFilter
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Utilities;
using System;
using System.Collections.Generic;
using System.Globalization;

#nullable disable
namespace Global.ZennoLab.Json.Linq.JsonPath;

internal class ArrayIndexFilter : PathFilter
{
  public int? Index { get; set; }

  public override IEnumerable<JToken> ExecuteFilter(
    IEnumerable<JToken> current,
    bool errorWhenNoMatch)
  {
    foreach (JToken jtoken1 in current)
    {
      int? index = this.Index;
      if (index.HasValue)
      {
        JToken t = jtoken1;
        int num = errorWhenNoMatch ? 1 : 0;
        index = this.Index;
        int valueOrDefault = index.GetValueOrDefault();
        JToken tokenIndex = PathFilter.GetTokenIndex(t, num != 0, valueOrDefault);
        if (tokenIndex != null)
          yield return tokenIndex;
      }
      else if (jtoken1 is JArray || jtoken1 is JConstructor)
      {
        foreach (JToken jtoken2 in (IEnumerable<JToken>) jtoken1)
          yield return jtoken2;
      }
      else if (errorWhenNoMatch)
        throw new JsonException("Index * not valid on {0}.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) jtoken1.GetType().Name));
    }
  }
}
