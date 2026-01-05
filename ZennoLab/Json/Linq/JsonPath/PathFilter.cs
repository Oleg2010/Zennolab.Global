// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Linq.JsonPath.PathFilter
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Utilities;
using System;
using System.Collections.Generic;
using System.Globalization;

#nullable disable
namespace Global.ZennoLab.Json.Linq.JsonPath;

internal abstract class PathFilter
{
  public abstract IEnumerable<JToken> ExecuteFilter(
    IEnumerable<JToken> current,
    bool errorWhenNoMatch);

  protected static JToken GetTokenIndex(JToken t, bool errorWhenNoMatch, int index)
  {
    JArray jarray = t as JArray;
    JConstructor jconstructor = t as JConstructor;
    if (jarray != null)
    {
      if (jarray.Count > index)
        return jarray[index];
      if (errorWhenNoMatch)
        throw new JsonException("Index {0} outside the bounds of JArray.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) index));
      return (JToken) null;
    }
    if (jconstructor != null)
    {
      if (jconstructor.Count > index)
        return jconstructor[(object) index];
      if (errorWhenNoMatch)
        throw new JsonException("Index {0} outside the bounds of JConstructor.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) index));
      return (JToken) null;
    }
    if (errorWhenNoMatch)
      throw new JsonException("Index {0} not valid on {1}.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) index, (object) t.GetType().Name));
    return (JToken) null;
  }
}
