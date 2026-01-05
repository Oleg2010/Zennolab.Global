// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Linq.IJEnumerable`1
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Collections;
using System.Collections.Generic;

#nullable disable
namespace Global.ZennoLab.Json.Linq;

public interface IJEnumerable<out T> : IEnumerable<T>, IEnumerable where T : JToken
{
  IJEnumerable<JToken> this[object key] { get; }
}
