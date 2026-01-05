// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.Fizzler.SelectorsCachingCompiler
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Global.Zennolab.Fizzler;

public static class SelectorsCachingCompiler
{
  public static Func<string, T> Create<T>(Func<string, T> compiler)
  {
    return SelectorsCachingCompiler.Create<T>(compiler, (IDictionary<string, T>) null);
  }

  public static Func<string, T> Create<T>(Func<string, T> compiler, IDictionary<string, T> cache)
  {
    if (compiler == null)
      throw new ArgumentNullException(nameof (compiler));
    return SelectorsCachingCompiler.CreateImpl<T>(compiler, cache ?? (IDictionary<string, T>) new Dictionary<string, T>((IEqualityComparer<string>) StringComparer.OrdinalIgnoreCase));
  }

  private static Func<string, T> CreateImpl<T>(
    Func<string, T> compiler,
    IDictionary<string, T> cache)
  {
    T obj;
    return (Func<string, T>) (selector => !cache.TryGetValue(selector, out obj) ? (cache[selector] = compiler(selector)) : obj);
  }
}
