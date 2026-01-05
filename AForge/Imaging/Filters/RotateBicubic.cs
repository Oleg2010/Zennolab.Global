// Decompiled with JetBrains decompiler
// Type: Global.AForge.Imaging.Filters.RotateBicubic
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Drawing.Imaging;

#nullable disable
namespace Global.AForge.Imaging.Filters;

public class RotateBicubic : FilterRotate
{
  public RotateBicubic(double angle)
    : base(angle)
  {
  }

  public RotateBicubic(double angle, bool keepSize)
    : base(angle, keepSize)
  {
  }

  protected override unsafe void ProcessFilter(BitmapData sourceData, BitmapData destinationData)
  {
    int width1 = sourceData.Width;
    int height1 = sourceData.Height;
    double num1 = (double) width1 / 2.0;
    double num2 = (double) height1 / 2.0;
    int width2 = destinationData.Width;
    int height2 = destinationData.Height;
    double num3 = (double) width2 / 2.0;
    double num4 = (double) height2 / 2.0;
    double num5 = -this._angle * Math.PI / 180.0;
    double num6 = Math.Cos(num5);
    double num7 = Math.Sin(num5);
    int stride = sourceData.Stride;
    int num8 = destinationData.Stride - (destinationData.PixelFormat == PixelFormat.Format8bppIndexed ? width2 : width2 * 3);
    byte r = this._fillColor.R;
    byte g = this._fillColor.G;
    byte b = this._fillColor.B;
    byte* pointer1 = (byte*) sourceData.Scan0.ToPointer();
    byte* pointer2 = (byte*) destinationData.Scan0.ToPointer();
    int num9 = height1 - 1;
    int num10 = width1 - 1;
    if (destinationData.PixelFormat == PixelFormat.Format8bppIndexed)
    {
      double num11 = -num4;
      for (int index1 = 0; index1 < height2; ++index1)
      {
        double num12 = -num3;
        int num13 = 0;
        while (num13 < width2)
        {
          double num14 = num6 * num12 + num7 * num11 + num1;
          double num15 = -num7 * num12 + num6 * num11 + num2;
          int num16 = (int) num14;
          int num17 = (int) num15;
          if (num16 < 0 || num17 < 0 || num16 >= width1 || num17 >= height1)
          {
            *pointer2 = g;
          }
          else
          {
            double num18 = num14 - (double) num16;
            double num19 = num15 - (double) num17;
            double num20 = 0.0;
            for (int index2 = -1; index2 < 3; ++index2)
            {
              double num21 = Interpolation.BiCubicKernel(num19 - (double) index2);
              int num22 = num17 + index2;
              if (num22 < 0)
                num22 = 0;
              if (num22 > num9)
                num22 = num9;
              for (int index3 = -1; index3 < 3; ++index3)
              {
                double num23 = num21 * Interpolation.BiCubicKernel((double) index3 - num18);
                int num24 = num16 + index3;
                if (num24 < 0)
                  num24 = 0;
                if (num24 > num10)
                  num24 = num10;
                num20 += num23 * (double) pointer1[num22 * stride + num24];
              }
            }
            *pointer2 = (byte) num20;
          }
          ++num12;
          ++num13;
          ++pointer2;
        }
        ++num11;
        pointer2 += num8;
      }
    }
    else
    {
      double num25 = -num4;
      for (int index4 = 0; index4 < height2; ++index4)
      {
        double num26 = -num3;
        int num27 = 0;
        while (num27 < width2)
        {
          double num28 = num6 * num26 + num7 * num25 + num1;
          double num29 = -num7 * num26 + num6 * num25 + num2;
          int num30 = (int) num28;
          int num31 = (int) num29;
          if (num30 < 0 || num31 < 0 || num30 >= width1 || num31 >= height1)
          {
            pointer2[2] = r;
            pointer2[1] = g;
            *pointer2 = b;
          }
          else
          {
            double num32 = num28 - (double) num30;
            double num33 = num29 - (double) num31;
            double num34;
            double num35 = num34 = 0.0;
            double num36 = num34;
            double num37 = num34;
            for (int index5 = -1; index5 < 3; ++index5)
            {
              double num38 = Interpolation.BiCubicKernel(num33 - (double) index5);
              int num39 = num31 + index5;
              if (num39 < 0)
                num39 = 0;
              if (num39 > num9)
                num39 = num9;
              for (int index6 = -1; index6 < 3; ++index6)
              {
                double num40 = num38 * Interpolation.BiCubicKernel((double) index6 - num32);
                int num41 = num30 + index6;
                if (num41 < 0)
                  num41 = 0;
                if (num41 > num10)
                  num41 = num10;
                byte* numPtr = pointer1 + num39 * stride + num41 * 3;
                num37 += num40 * (double) numPtr[2];
                num36 += num40 * (double) numPtr[1];
                num35 += num40 * (double) *numPtr;
              }
            }
            pointer2[2] = (byte) num37;
            pointer2[1] = (byte) num36;
            *pointer2 = (byte) num35;
          }
          ++num26;
          ++num27;
          pointer2 += 3;
        }
        ++num25;
        pointer2 += num8;
      }
    }
  }
}
