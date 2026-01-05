// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Serialization.CachedAttributeGetter`1
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Utilities;
using System;

#nullable disable
namespace Global.ZennoLab.Json.Serialization;

internal static class CachedAttributeGetter<T> where T : Attribute
{
  private static readonly ThreadSafeStore<object, T> _typeAttributeCache = new ThreadSafeStore<object, T>(new Func<object, T>(JsonTypeReflector.GetAttribute<T>));

  public static T GetAttribute(object type)
  {
    return CachedAttributeGetter<T>._typeAttributeCache.Get(type);
  }
}
