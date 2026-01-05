// Decompiled with JetBrains decompiler
// Type: Global.SpecialClass.MyRandom
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Threading;

#nullable disable
namespace Global.SpecialClass;

[Serializable]
public class MyRandom : IDisposable
{
  private int _seed = Environment.TickCount;
  private readonly ThreadLocal<Random> value;

  public MyRandom() => this.value = new ThreadLocal<Random>(new Func<Random>(this.GetRandom));

  public MyRandom(int seed)
  {
    this._seed = seed;
    this.value = new ThreadLocal<Random>(new Func<Random>(this.GetRandom));
  }

  private Random GetRandom() => new Random(Interlocked.Add(ref this._seed, 1367));

  public int GetNext() => this.value.Value.Next();

  public int GetNext(int max) => this.value.Value.Next(max);

  public int GetNext(int min, int max) => this.value.Value.Next(min, max);

  public bool GetNextBoolean() => this.value.Value.NextDouble() > 0.5;

  public double GetNextDouble() => this.value.Value.NextDouble();

  public static int GetSeed() => StaticRandom.Value.Next();

  public void Dispose() => this.value?.Dispose();
}
