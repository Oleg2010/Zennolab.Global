// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.HtmlAgilityPack.Utilities
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Collections.Generic;

#nullable disable
namespace Global.Zennolab.HtmlAgilityPack;

internal static class Utilities
{
  public static TValue GetDictionaryValueOrNull<TKey, TValue>(
    Dictionary<TKey, TValue> dict,
    TKey key)
    where TKey : class
  {
    return !dict.ContainsKey(key) ? default (TValue) : dict[key];
  }
}
