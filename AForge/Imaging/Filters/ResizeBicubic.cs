// Decompiled with JetBrains decompiler
// Type: Global.AForge.Imaging.Filters.ResizeBicubic
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Drawing.Imaging;

#nullable disable
namespace Global.AForge.Imaging.Filters;

public class ResizeBicubic(int newWidth, int newHeight) : FilterResize(newWidth, newHeight)
{
  protected override unsafe void ProcessFilter(BitmapData sourceData, BitmapData destinationData)
  {
    int width = sourceData.Width;
    int height = sourceData.Height;
    int num1 = sourceData.PixelFormat == PixelFormat.Format8bppIndexed ? 1 : 3;
    int stride = sourceData.Stride;
    int num2 = destinationData.Stride - num1 * this._newWidth;
    double num3 = (double) width / (double) this._newWidth;
    double num4 = (double) height / (double) this._newHeight;
    byte* pointer1 = (byte*) sourceData.Scan0.ToPointer();
    byte* pointer2 = (byte*) destinationData.Scan0.ToPointer();
    int num5 = height - 1;
    int num6 = width - 1;
    if (destinationData.PixelFormat == PixelFormat.Format8bppIndexed)
    {
      for (int index1 = 0; index1 < this._newHeight; ++index1)
      {
        int num7;
        double num8 = (double) (num7 = (int) ((double) index1 * num4 - 0.5)) - (double) num7;
        int num9 = 0;
        while (num9 < this._newWidth)
        {
          int num10;
          double num11 = (double) (num10 = (int) ((double) num9 * num3 - 0.5)) - (double) num10;
          double num12 = 0.0;
          for (int index2 = -1; index2 < 3; ++index2)
          {
            double num13 = Interpolation.BiCubicKernel(num8 - (double) index2);
            int num14 = num7 + index2;
            if (num14 < 0)
              num14 = 0;
            if (num14 > num5)
              num14 = num5;
            for (int index3 = -1; index3 < 3; ++index3)
            {
              double num15 = num13 * Interpolation.BiCubicKernel((double) index3 - num11);
              int num16 = num10 + index3;
              if (num16 < 0)
                num16 = 0;
              if (num16 > num6)
                num16 = num6;
              num12 += num15 * (double) pointer1[num14 * stride + num16];
            }
          }
          *pointer2 = (byte) num12;
          ++num9;
          ++pointer2;
        }
        pointer2 += num2;
      }
    }
    else
    {
      for (int index4 = 0; index4 < this._newHeight; ++index4)
      {
        int num17;
        double num18 = (double) (num17 = (int) ((double) index4 * num4 - 0.5)) - (double) num17;
        int num19 = 0;
        while (num19 < this._newWidth)
        {
          int num20;
          double num21 = (double) (num20 = (int) ((double) num19 * num3 - 0.5)) - (double) num20;
          double num22;
          double num23 = num22 = 0.0;
          double num24 = num22;
          double num25 = num22;
          for (int index5 = -1; index5 < 3; ++index5)
          {
            double num26 = Interpolation.BiCubicKernel(num18 - (double) index5);
            int num27 = num17 + index5;
            if (num27 < 0)
              num27 = 0;
            if (num27 > num5)
              num27 = num5;
            for (int index6 = -1; index6 < 3; ++index6)
            {
              double num28 = num26 * Interpolation.BiCubicKernel((double) index6 - num21);
              int num29 = num20 + index6;
              if (num29 < 0)
                num29 = 0;
              if (num29 > num6)
                num29 = num6;
              byte* numPtr = pointer1 + num27 * stride + num29 * 3;
              num25 += num28 * (double) numPtr[2];
              num24 += num28 * (double) numPtr[1];
              num23 += num28 * (double) *numPtr;
            }
          }
          pointer2[2] = (byte) num25;
          pointer2[1] = (byte) num24;
          *pointer2 = (byte) num23;
          ++num19;
          pointer2 += 3;
        }
        pointer2 += num2;
      }
    }
  }
}
