// Decompiled with JetBrains decompiler
// Type: Global.AForge.Imaging.Filters.CannyEdgeDetector
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Drawing;
using System.Drawing.Imaging;

#nullable disable
namespace Global.AForge.Imaging.Filters;

public class CannyEdgeDetector : FilterColorToGray
{
  private IFilter _grayscaleFilter = (IFilter) new GrayscaleBT709();
  private GaussianBlur _gaussianFilter = new GaussianBlur();
  private byte _lowThreshold = 20;
  private byte _highThreshold = 100;
  private static int[,] _xKernel = new int[3, 3]
  {
    {
      -1,
      0,
      1
    },
    {
      -2,
      0,
      2
    },
    {
      -1,
      0,
      1
    }
  };
  private static int[,] _yKernel = new int[3, 3]
  {
    {
      1,
      2,
      1
    },
    {
      0,
      0,
      0
    },
    {
      -1,
      -2,
      -1
    }
  };

  public byte LowThreshold
  {
    get => this._lowThreshold;
    set => this._lowThreshold = value;
  }

  public byte HighThreshold
  {
    get => this._highThreshold;
    set => this._highThreshold = value;
  }

  public double GaussianSigma
  {
    get => this._gaussianFilter.Sigma;
    set => this._gaussianFilter.Sigma = value;
  }

  public int GaussianSize
  {
    get => this._gaussianFilter.Size;
    set => this._gaussianFilter.Size = value;
  }

  public CannyEdgeDetector()
  {
  }

  public CannyEdgeDetector(byte lowThreshold, byte highThreshold)
  {
    this._lowThreshold = lowThreshold;
    this._highThreshold = highThreshold;
  }

  public CannyEdgeDetector(byte lowThreshold, byte highThreshold, double sigma)
  {
    this._lowThreshold = lowThreshold;
    this._highThreshold = highThreshold;
    this._gaussianFilter.Sigma = sigma;
  }

  protected override unsafe void ProcessFilter(BitmapData sourceData, BitmapData destinationData)
  {
    int width = sourceData.Width;
    int height = sourceData.Height;
    int num1 = width - 1;
    int num2 = height - 1;
    int stride = destinationData.Stride;
    int num3 = stride - width;
    double num4 = 180.0 / Math.PI;
    float num5 = 0.0f;
    float num6 = 0.0f;
    byte[] numArray1 = new byte[width * height];
    Bitmap bitmap1 = (Bitmap) null;
    BitmapData bitmapdata1 = (BitmapData) null;
    if (sourceData.PixelFormat != PixelFormat.Format8bppIndexed)
    {
      bitmap1 = this._grayscaleFilter.Apply(sourceData);
      bitmapdata1 = bitmap1.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format8bppIndexed);
      sourceData = bitmapdata1;
    }
    Bitmap bitmap2 = this._gaussianFilter.Apply(sourceData);
    BitmapData bitmapdata2 = bitmap2.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format8bppIndexed);
    float[,] numArray2 = new float[width, height];
    float val1 = float.NegativeInfinity;
    IntPtr scan0 = bitmapdata2.Scan0;
    byte* numPtr1 = (byte*) ((IntPtr) scan0.ToPointer() + stride);
    int num7 = width;
    for (int index1 = 1; index1 < num2; ++index1)
    {
      byte* numPtr2 = numPtr1 + 1;
      int index2 = num7 + 1;
      int index3 = 1;
      while (index3 < num1)
      {
        double num8;
        double num9 = num8 = 0.0;
        for (int index4 = 0; index4 < 3; ++index4)
        {
          int num10 = index4 - 1;
          for (int index5 = 0; index5 < 3; ++index5)
          {
            double num11 = (double) numPtr2[num10 * stride + index5 - 1];
            num9 += num11 * (double) CannyEdgeDetector._xKernel[index4, index5];
            num8 += num11 * (double) CannyEdgeDetector._yKernel[index4, index5];
          }
        }
        numArray2[index3, index1] = (float) Math.Sqrt(num9 * num9 + num8 * num8);
        val1 = Math.Max(val1, numArray2[index3, index1]);
        double num12;
        if (num9 == 0.0)
        {
          num12 = num8 == 0.0 ? 0.0 : 90.0;
        }
        else
        {
          double d = num8 / num9;
          double num13 = d >= 0.0 ? Math.Atan(d) * num4 : 180.0 - Math.Atan(-d) * num4;
          num12 = num13 >= 22.5 ? (num13 >= 67.5 ? (num13 >= 112.5 ? (num13 >= 157.5 ? 0.0 : 135.0) : 90.0) : 45.0) : 0.0;
        }
        numArray1[index2] = (byte) num12;
        ++index3;
        ++numPtr2;
        ++index2;
      }
      numPtr1 = numPtr2 + (num3 + 1);
      num7 = index2 + 1;
    }
    scan0 = destinationData.Scan0;
    byte* numPtr3 = (byte*) ((IntPtr) scan0.ToPointer() + stride);
    int num14 = width;
    for (int index6 = 1; index6 < num2; ++index6)
    {
      byte* numPtr4 = numPtr3 + 1;
      int index7 = num14 + 1;
      int index8 = 1;
      while (index8 < num1)
      {
        switch (numArray1[index7])
        {
          case 0:
            num5 = numArray2[index8 - 1, index6];
            num6 = numArray2[index8 + 1, index6];
            break;
          case 45:
            num5 = numArray2[index8 - 1, index6 + 1];
            num6 = numArray2[index8 + 1, index6 - 1];
            break;
          case 90:
            num5 = numArray2[index8, index6 + 1];
            num6 = numArray2[index8, index6 - 1];
            break;
          case 135:
            num5 = numArray2[index8 + 1, index6 + 1];
            num6 = numArray2[index8 - 1, index6 - 1];
            break;
        }
        *numPtr4 = (double) numArray2[index8, index6] < (double) num5 || (double) numArray2[index8, index6] < (double) num6 ? (byte) 0 : (byte) ((double) numArray2[index8, index6] / (double) val1 * (double) byte.MaxValue);
        ++index8;
        ++numPtr4;
        ++index7;
      }
      numPtr3 = numPtr4 + (num3 + 1);
      num14 = index7 + 1;
    }
    scan0 = destinationData.Scan0;
    byte* numPtr5 = (byte*) ((IntPtr) scan0.ToPointer() + stride);
    int num15 = width;
    for (int index = 1; index < num2; ++index)
    {
      byte* numPtr6 = numPtr5 + 1;
      int num16 = num15 + 1;
      int num17 = 1;
      while (num17 < num1)
      {
        if ((int) *numPtr6 < (int) this._highThreshold)
        {
          if ((int) *numPtr6 < (int) this._lowThreshold)
            *numPtr6 = (byte) 0;
          else if ((int) numPtr6[-1] < (int) this._highThreshold && (int) numPtr6[1] < (int) this._highThreshold && (int) numPtr6[-stride - 1] < (int) this._highThreshold && (int) numPtr6[-stride] < (int) this._highThreshold && (int) numPtr6[-stride + 1] < (int) this._highThreshold && (int) numPtr6[stride - 1] < (int) this._highThreshold && (int) numPtr6[stride] < (int) this._highThreshold && (int) numPtr6[stride + 1] < (int) this._highThreshold)
            *numPtr6 = (byte) 0;
        }
        ++num17;
        ++numPtr6;
        ++num16;
      }
      numPtr5 = numPtr6 + (num3 + 1);
      num15 = num16 + 1;
    }
    bitmap2.UnlockBits(bitmapdata2);
    bitmap2.Dispose();
    if (bitmapdata1 == null)
      return;
    bitmap1.UnlockBits(bitmapdata1);
    bitmap1.Dispose();
  }
}
