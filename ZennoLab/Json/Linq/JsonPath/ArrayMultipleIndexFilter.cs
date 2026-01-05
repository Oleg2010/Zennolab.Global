// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Linq.JsonPath.ArrayMultipleIndexFilter
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Collections.Generic;

#nullable disable
namespace Global.ZennoLab.Json.Linq.JsonPath;

internal class ArrayMultipleIndexFilter : PathFilter
{
  public List<int> Indexes { get; set; }

  public override IEnumerable<JToken> ExecuteFilter(
    IEnumerable<JToken> current,
    bool errorWhenNoMatch)
  {
    foreach (JToken t in current)
    {
      foreach (int index in this.Indexes)
      {
        JToken tokenIndex = PathFilter.GetTokenIndex(t, errorWhenNoMatch, index);
        if (tokenIndex != null)
          yield return tokenIndex;
      }
    }
  }
}
