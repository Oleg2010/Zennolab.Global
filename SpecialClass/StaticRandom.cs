// Decompiled with JetBrains decompiler
// Type: Global.SpecialClass.StaticRandom
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Threading;

#nullable disable
namespace Global.SpecialClass;

public static class StaticRandom
{
  private static int _seed = Environment.TickCount;
  private static readonly ThreadLocal<Random> _random = new ThreadLocal<Random>((Func<Random>) (() => new Random(Interlocked.Add(ref StaticRandom._seed, 1367))));

  public static Random Value => StaticRandom._random.Value;
}
