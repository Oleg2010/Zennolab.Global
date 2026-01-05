// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Linq.JTokenEqualityComparer
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Collections.Generic;

#nullable disable
namespace Global.ZennoLab.Json.Linq;

public class JTokenEqualityComparer : IEqualityComparer<JToken>
{
  public bool Equals(JToken x, JToken y) => JToken.DeepEquals(x, y);

  public int GetHashCode(JToken obj) => obj == null ? 0 : obj.GetDeepHashCode();
}
