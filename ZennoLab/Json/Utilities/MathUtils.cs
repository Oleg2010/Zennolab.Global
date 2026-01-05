// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Utilities.MathUtils
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.ZennoLab.Json.Utilities;

internal static class MathUtils
{
  public static int IntLength(ulong i)
  {
    if (i < 10000000000UL)
    {
      if (i < 10UL)
        return 1;
      if (i < 100UL)
        return 2;
      if (i < 1000UL)
        return 3;
      if (i < 10000UL)
        return 4;
      if (i < 100000UL)
        return 5;
      if (i < 1000000UL)
        return 6;
      if (i < 10000000UL)
        return 7;
      if (i < 100000000UL)
        return 8;
      return i < 1000000000UL ? 9 : 10;
    }
    if (i < 100000000000UL)
      return 11;
    if (i < 1000000000000UL)
      return 12;
    if (i < 10000000000000UL)
      return 13;
    if (i < 100000000000000UL)
      return 14;
    if (i < 1000000000000000UL)
      return 15;
    if (i < 10000000000000000UL)
      return 16 /*0x10*/;
    if (i < 100000000000000000UL)
      return 17;
    if (i < 1000000000000000000UL)
      return 18;
    return i < 10000000000000000000UL ? 19 : 20;
  }

  public static char IntToHex(int n) => n <= 9 ? (char) (n + 48 /*0x30*/) : (char) (n - 10 + 97);

  public static int? Min(int? val1, int? val2)
  {
    if (!val1.HasValue)
      return val2;
    return !val2.HasValue ? val1 : new int?(Math.Min(val1.GetValueOrDefault(), val2.GetValueOrDefault()));
  }

  public static int? Max(int? val1, int? val2)
  {
    if (!val1.HasValue)
      return val2;
    return !val2.HasValue ? val1 : new int?(Math.Max(val1.GetValueOrDefault(), val2.GetValueOrDefault()));
  }

  public static double? Max(double? val1, double? val2)
  {
    if (!val1.HasValue)
      return val2;
    return !val2.HasValue ? val1 : new double?(Math.Max(val1.GetValueOrDefault(), val2.GetValueOrDefault()));
  }

  public static bool ApproxEquals(double d1, double d2)
  {
    if (d1 == d2)
      return true;
    double num1 = (Math.Abs(d1) + Math.Abs(d2) + 10.0) * 2.2204460492503131E-16;
    double num2 = d1 - d2;
    return -num1 < num2 && num1 > num2;
  }
}
