// Decompiled with JetBrains decompiler
// Type: Global.AForge.Imaging.Filters.Convolution
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Drawing;
using System.Drawing.Imaging;

#nullable disable
namespace Global.AForge.Imaging.Filters;

public class Convolution : FilterAnyToAnyUsingCopyPartial
{
  private int[,] _kernel;
  private int _divisor = 1;
  private int _size;
  private bool _dynamicDivisorForEdges = true;

  public int[,] Kernel
  {
    get => this._kernel;
    set
    {
      int length = value.GetLength(0);
      this._kernel = length == value.GetLength(1) && length >= 3 && length <= 25 && length % 2 != 0 ? value : throw new ArgumentException("Invalid kernel size");
      this._size = length;
    }
  }

  public int Divisor
  {
    get => this._divisor;
    set
    {
      this._divisor = value != 0 ? value : throw new ArgumentException("Divisor can not be equal to zero");
    }
  }

  public bool DynamicDivisorForEdges
  {
    get => this._dynamicDivisorForEdges;
    set => this._dynamicDivisorForEdges = value;
  }

  public Convolution(int[,] kernel)
    : this(kernel, 1)
  {
    this._divisor = 0;
    int index1 = 0;
    for (int length1 = kernel.GetLength(0); index1 < length1; ++index1)
    {
      int index2 = 0;
      for (int length2 = kernel.GetLength(1); index2 < length2; ++index2)
        this._divisor += kernel[index1, index2];
    }
    if (this._divisor != 0)
      return;
    this._divisor = 1;
  }

  public Convolution(int[,] kernel, int divisor)
  {
    this.Kernel = kernel;
    this.Divisor = divisor;
  }

  protected override unsafe void ProcessFilter(
    IntPtr sourceData,
    BitmapData destinationData,
    Rectangle rect)
  {
    int num1 = destinationData.PixelFormat == PixelFormat.Format8bppIndexed ? 1 : 3;
    int left = rect.Left;
    int top = rect.Top;
    int num2 = left + rect.Width;
    int num3 = top + rect.Height;
    int stride = destinationData.Stride;
    int num4 = stride - rect.Width * num1;
    int num5 = this._size >> 1;
    int num6 = this._size * this._size;
    byte* pointer1 = (byte*) sourceData.ToPointer();
    byte* pointer2 = (byte*) destinationData.Scan0.ToPointer();
    byte* numPtr1 = pointer1 + (top * stride + left * num1);
    byte* numPtr2 = pointer2 + (top * stride + left * num1);
    if (destinationData.PixelFormat == PixelFormat.Format8bppIndexed)
    {
      for (int index1 = top; index1 < num3; ++index1)
      {
        int num7 = left;
        while (num7 < num2)
        {
          int num8;
          long num9;
          long num10 = num9 = (long) (num8 = 0);
          for (int index2 = 0; index2 < this._size; ++index2)
          {
            int num11 = index2 - num5;
            int num12 = index1 + num11;
            if (num12 >= top)
            {
              if (num12 < num3)
              {
                for (int index3 = 0; index3 < this._size; ++index3)
                {
                  int num13 = index3 - num5;
                  int num14 = num7 + num13;
                  if (num14 >= left && num14 < num2)
                  {
                    int num15 = this._kernel[index2, index3];
                    num9 += (long) num15;
                    num10 += (long) (num15 * (int) numPtr1[num11 * stride + num13]);
                    ++num8;
                  }
                }
              }
              else
                break;
            }
          }
          if (num8 == num6)
            num9 = (long) this._divisor;
          else if (!this._dynamicDivisorForEdges)
            num9 = (long) this._divisor;
          if (num9 != 0L)
            num10 /= num9;
          *numPtr2 = num10 > (long) byte.MaxValue ? byte.MaxValue : (num10 < 0L ? (byte) 0 : (byte) num10);
          ++num7;
          ++numPtr1;
          ++numPtr2;
        }
        numPtr1 += num4;
        numPtr2 += num4;
      }
    }
    else
    {
      for (int index4 = top; index4 < num3; ++index4)
      {
        int num16 = left;
        while (num16 < num2)
        {
          int num17;
          long num18;
          long num19 = num18 = (long) (num17 = 0);
          long num20 = num18;
          long num21 = num18;
          long num22 = num18;
          for (int index5 = 0; index5 < this._size; ++index5)
          {
            int num23 = index5 - num5;
            int num24 = index4 + num23;
            if (num24 >= top)
            {
              if (num24 < num3)
              {
                for (int index6 = 0; index6 < this._size; ++index6)
                {
                  int num25 = index6 - num5;
                  int num26 = num16 + num25;
                  if (num26 >= left && num26 < num2)
                  {
                    int num27 = this._kernel[index5, index6];
                    byte* numPtr3 = numPtr1 + (num23 * stride + num25 * 3);
                    num19 += (long) num27;
                    num22 += (long) (num27 * (int) numPtr3[2]);
                    num21 += (long) (num27 * (int) numPtr3[1]);
                    num20 += (long) (num27 * (int) *numPtr3);
                    ++num17;
                  }
                }
              }
              else
                break;
            }
          }
          if (num17 == num6)
            num19 = (long) this._divisor;
          else if (!this._dynamicDivisorForEdges)
            num19 = (long) this._divisor;
          if (num19 != 0L)
          {
            num22 /= num19;
            num21 /= num19;
            num20 /= num19;
          }
          numPtr2[2] = num22 > (long) byte.MaxValue ? byte.MaxValue : (num22 < 0L ? (byte) 0 : (byte) num22);
          numPtr2[1] = num21 > (long) byte.MaxValue ? byte.MaxValue : (num21 < 0L ? (byte) 0 : (byte) num21);
          *numPtr2 = num20 > (long) byte.MaxValue ? byte.MaxValue : (num20 < 0L ? (byte) 0 : (byte) num20);
          ++num16;
          numPtr1 += 3;
          numPtr2 += 3;
        }
        numPtr1 += num4;
        numPtr2 += num4;
      }
    }
  }
}
