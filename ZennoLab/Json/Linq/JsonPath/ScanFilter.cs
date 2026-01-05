// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Linq.JsonPath.ScanFilter
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Collections.Generic;

#nullable disable
namespace Global.ZennoLab.Json.Linq.JsonPath;

internal class ScanFilter : PathFilter
{
  public string Name { get; set; }

  public override IEnumerable<JToken> ExecuteFilter(
    IEnumerable<JToken> current,
    bool errorWhenNoMatch)
  {
    foreach (JToken root in current)
    {
      if (this.Name == null)
        yield return root;
      JToken value = root;
      JToken jtoken = root;
      while (true)
      {
        if (jtoken != null && jtoken.HasValues)
        {
          value = jtoken.First;
        }
        else
        {
          while (value != null && value != root && value == value.Parent.Last)
            value = (JToken) value.Parent;
          if (value != null && value != root)
            value = value.Next;
          else
            break;
        }
        if (value is JProperty jproperty)
        {
          if (jproperty.Name == this.Name)
            yield return jproperty.Value;
        }
        else if (this.Name == null)
          yield return value;
        jtoken = (JToken) (value as JContainer);
      }
      value = (JToken) null;
    }
  }
}
