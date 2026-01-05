// Decompiled with JetBrains decompiler
// Type: Global.AForge.Imaging.ColorConverter
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.AForge.Imaging;

public sealed class ColorConverter
{
  private ColorConverter()
  {
  }

  public static void RGB2HSL(RGB rgb, HSL hsl)
  {
    double val1 = (double) rgb.Red / (double) byte.MaxValue;
    double val2_1 = (double) rgb.Green / (double) byte.MaxValue;
    double val2_2 = (double) rgb.Blue / (double) byte.MaxValue;
    double num1 = Math.Min(Math.Min(val1, val2_1), val2_2);
    double num2 = Math.Max(Math.Max(val1, val2_1), val2_2);
    double num3 = num2 - num1;
    hsl.Luminance = (num2 + num1) / 2.0;
    if (num3 == 0.0)
    {
      hsl.Hue = 0;
      hsl.Saturation = 0.0;
    }
    else
    {
      hsl.Saturation = hsl.Luminance < 0.5 ? num3 / (num2 + num1) : num3 / (2.0 - num2 - num1);
      double num4 = ((num2 - val1) / 6.0 + num3 / 2.0) / num3;
      double num5 = ((num2 - val2_1) / 6.0 + num3 / 2.0) / num3;
      double num6 = ((num2 - val2_2) / 6.0 + num3 / 2.0) / num3;
      double num7 = val1 != num2 ? (val2_1 != num2 ? 2.0 / 3.0 + num5 - num4 : 1.0 / 3.0 + num4 - num6) : num6 - num5;
      if (num7 < 0.0)
        ++num7;
      if (num7 > 1.0)
        --num7;
      hsl.Hue = (int) (num7 * 360.0);
    }
  }

  public static void HSL2RGB(HSL hsl, RGB rgb)
  {
    if (hsl.Saturation == 0.0)
    {
      rgb.Red = rgb.Green = rgb.Blue = (byte) (hsl.Luminance * (double) byte.MaxValue);
    }
    else
    {
      double vH = (double) hsl.Hue / 360.0;
      double v2 = hsl.Luminance < 0.5 ? hsl.Luminance * (1.0 + hsl.Saturation) : hsl.Luminance + hsl.Saturation - hsl.Luminance * hsl.Saturation;
      double v1 = 2.0 * hsl.Luminance - v2;
      rgb.Red = (byte) ((double) byte.MaxValue * ColorConverter.Hue_2_RGB(v1, v2, vH + 1.0 / 3.0));
      rgb.Green = (byte) ((double) byte.MaxValue * ColorConverter.Hue_2_RGB(v1, v2, vH));
      rgb.Blue = (byte) ((double) byte.MaxValue * ColorConverter.Hue_2_RGB(v1, v2, vH - 1.0 / 3.0));
    }
  }

  public static void RGB2YCbCr(RGB rgb, YCbCr ycbcr)
  {
    double num1 = (double) rgb.Red / (double) byte.MaxValue;
    double num2 = (double) rgb.Green / (double) byte.MaxValue;
    double num3 = (double) rgb.Blue / (double) byte.MaxValue;
    ycbcr.Y = 0.2989 * num1 + 0.5866 * num2 + 0.1145 * num3;
    ycbcr.Cb = -0.1687 * num1 - 0.3313 * num2 + 0.5 * num3;
    ycbcr.Cr = 0.5 * num1 - 0.4184 * num2 - 51.0 / 625.0 * num3;
  }

  public static void YCbCr2RGB(YCbCr ycbcr, RGB rgb)
  {
    double num1 = Math.Max(0.0, Math.Min(1.0, ycbcr.Y + 0.0 * ycbcr.Cb + 1.4022 * ycbcr.Cr));
    double num2 = Math.Max(0.0, Math.Min(1.0, ycbcr.Y - 216.0 / 625.0 * ycbcr.Cb - 0.7145 * ycbcr.Cr));
    double num3 = Math.Max(0.0, Math.Min(1.0, ycbcr.Y + 1.771 * ycbcr.Cb + 0.0 * ycbcr.Cr));
    rgb.Red = (byte) (num1 * (double) byte.MaxValue);
    rgb.Green = (byte) (num2 * (double) byte.MaxValue);
    rgb.Blue = (byte) (num3 * (double) byte.MaxValue);
  }

  private static double Hue_2_RGB(double v1, double v2, double vH)
  {
    if (vH < 0.0)
      ++vH;
    if (vH > 1.0)
      --vH;
    if (6.0 * vH < 1.0)
      return v1 + (v2 - v1) * 6.0 * vH;
    if (2.0 * vH < 1.0)
      return v2;
    return 3.0 * vH < 2.0 ? v1 + (v2 - v1) * (2.0 / 3.0 - vH) * 6.0 : v1;
  }
}
