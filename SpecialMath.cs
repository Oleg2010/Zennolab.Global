// Decompiled with JetBrains decompiler
// Type: Global.SpecialMath
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global;

public class SpecialMath
{
  public static int NormalDistribution(int height, double part, int begin, int end)
  {
    if (part < 0.01)
      return begin;
    if (part > 1.0)
      part = 1.0;
    if (height <= 0 || begin == end)
      return begin;
    if (begin > end)
    {
      int num = begin;
      begin = end;
      end = num;
    }
    Random random;
    lock (Variables.MainRandom)
      random = new Random(Variables.MainRandom.GetNext());
    double num1;
    double num2;
    for (num1 = 3.0; num1 > part; num1 = num2 / (double) height)
    {
      num2 = 0.0;
      for (int index = 0; index < height; ++index)
        num2 += random.NextDouble();
    }
    return Convert.ToInt32(num1 / part * (double) (end - begin) + (double) begin);
  }
}
