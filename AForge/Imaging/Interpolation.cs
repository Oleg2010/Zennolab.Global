// Decompiled with JetBrains decompiler
// Type: Global.AForge.Imaging.Interpolation
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.AForge.Imaging;

internal class Interpolation
{
  public static double BiCubicKernel(double x)
  {
    if (x > 2.0)
      return 0.0;
    double num1 = x - 1.0;
    double num2 = x + 1.0;
    double num3 = x + 2.0;
    return 1.0 / 6.0 * ((num3 <= 0.0 ? 0.0 : num3 * num3 * num3) - 4.0 * (num2 <= 0.0 ? 0.0 : num2 * num2 * num2) + 6.0 * (x <= 0.0 ? 0.0 : x * x * x) - 4.0 * (num1 <= 0.0 ? 0.0 : num1 * num1 * num1));
  }
}
