// Decompiled with JetBrains decompiler
// Type: Global.AForge.Imaging.Drawing
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Drawing;
using System.Drawing.Imaging;

#nullable disable
namespace Global.AForge.Imaging;

public class Drawing
{
  private Drawing()
  {
  }

  public static unsafe void FillRectangle(BitmapData imageData, System.Drawing.Rectangle rectangle, Color color)
  {
    int num1 = imageData.PixelFormat == PixelFormat.Format24bppRgb || imageData.PixelFormat == PixelFormat.Format8bppIndexed ? imageData.Width : throw new ArgumentException("Source image can be graysclae (8 bpp indexed) or color (24 bpp) image only");
    int height = imageData.Height;
    int stride = imageData.Stride;
    int x = rectangle.X;
    int y = rectangle.Y;
    int val2_1 = rectangle.X + rectangle.Width - 1;
    int val2_2 = rectangle.Y + rectangle.Height - 1;
    if (x >= num1 || y >= height || val2_1 < 0 || val2_2 < 0)
      return;
    int num2 = Math.Max(0, x);
    int num3 = Math.Min(num1 - 1, val2_1);
    int num4 = Math.Max(0, y);
    int num5 = Math.Min(height - 1, val2_2);
    byte* dst = (byte*) ((IntPtr) imageData.Scan0.ToPointer() + num4 * stride + num2 * (imageData.PixelFormat == PixelFormat.Format8bppIndexed ? 1 : 3));
    if (imageData.PixelFormat == PixelFormat.Format8bppIndexed)
    {
      byte filler = (byte) (17.0 / 80.0 * (double) color.R + 0.7154 * (double) color.G + 0.0721 * (double) color.B);
      int count = num3 - num2 + 1;
      for (int index = num4; index <= num5; ++index)
      {
        Win32.memset(dst, (int) filler, count);
        dst += stride;
      }
    }
    else
    {
      byte r = color.R;
      byte g = color.G;
      byte b = color.B;
      int num6 = stride - (num3 - num2 + 1) * 3;
      for (int index = num4; index <= num5; ++index)
      {
        int num7 = num2;
        while (num7 <= num3)
        {
          dst[2] = r;
          dst[1] = g;
          *dst = b;
          ++num7;
          dst += 3;
        }
        dst += num6;
      }
    }
  }

  public static unsafe void Rectangle(BitmapData imageData, System.Drawing.Rectangle rectangle, Color color)
  {
    int num1 = imageData.PixelFormat == PixelFormat.Format24bppRgb || imageData.PixelFormat == PixelFormat.Format8bppIndexed ? imageData.Width : throw new ArgumentException("Source image can be graysclae (8 bpp indexed) or color (24 bpp) image only");
    int height = imageData.Height;
    int stride = imageData.Stride;
    int x = rectangle.X;
    int y = rectangle.Y;
    int val2_1 = rectangle.X + rectangle.Width - 1;
    int val2_2 = rectangle.Y + rectangle.Height - 1;
    if (x >= num1 || y >= height || val2_1 < 0 || val2_2 < 0)
      return;
    int num2 = Math.Max(0, x);
    int num3 = Math.Min(num1 - 1, val2_1);
    int num4 = Math.Max(0, y);
    int num5 = Math.Min(height - 1, val2_2);
    if (imageData.PixelFormat == PixelFormat.Format8bppIndexed)
    {
      byte filler = (byte) (17.0 / 80.0 * (double) color.R + 0.7154 * (double) color.G + 0.0721 * (double) color.B);
      IntPtr scan0;
      if (y >= 0)
      {
        scan0 = imageData.Scan0;
        Win32.memset((byte*) ((IntPtr) scan0.ToPointer() + y * stride + num2), (int) filler, num3 - num2);
      }
      if (val2_2 < height)
      {
        scan0 = imageData.Scan0;
        Win32.memset((byte*) ((IntPtr) scan0.ToPointer() + val2_2 * stride + num2), (int) filler, num3 - num2);
      }
      if (x >= 0)
      {
        scan0 = imageData.Scan0;
        byte* numPtr = (byte*) ((IntPtr) scan0.ToPointer() + num4 * stride + x);
        int num6 = num4;
        while (num6 <= num5)
        {
          *numPtr = filler;
          ++num6;
          numPtr += stride;
        }
      }
      if (val2_1 >= num1)
        return;
      scan0 = imageData.Scan0;
      byte* numPtr1 = (byte*) ((IntPtr) scan0.ToPointer() + num4 * stride + val2_1);
      int num7 = num4;
      while (num7 <= num5)
      {
        *numPtr1 = filler;
        ++num7;
        numPtr1 += stride;
      }
    }
    else
    {
      byte r = color.R;
      byte g = color.G;
      byte b = color.B;
      IntPtr scan0;
      if (y >= 0)
      {
        scan0 = imageData.Scan0;
        byte* numPtr = (byte*) ((IntPtr) scan0.ToPointer() + y * stride + num2 * 3);
        int num8 = num2;
        while (num8 <= num3)
        {
          numPtr[2] = r;
          numPtr[1] = g;
          *numPtr = b;
          ++num8;
          numPtr += 3;
        }
      }
      if (val2_2 < height)
      {
        scan0 = imageData.Scan0;
        byte* numPtr = (byte*) ((IntPtr) scan0.ToPointer() + val2_2 * stride + num2 * 3);
        int num9 = num2;
        while (num9 <= num3)
        {
          numPtr[2] = r;
          numPtr[1] = g;
          *numPtr = b;
          ++num9;
          numPtr += 3;
        }
      }
      if (x >= 0)
      {
        scan0 = imageData.Scan0;
        byte* numPtr = (byte*) ((IntPtr) scan0.ToPointer() + num4 * stride + x * 3);
        int num10 = num4;
        while (num10 <= num5)
        {
          numPtr[2] = r;
          numPtr[1] = g;
          *numPtr = b;
          ++num10;
          numPtr += stride;
        }
      }
      if (val2_1 >= num1)
        return;
      scan0 = imageData.Scan0;
      byte* numPtr2 = (byte*) ((IntPtr) scan0.ToPointer() + num4 * stride + val2_1 * 3);
      int num11 = num4;
      while (num11 <= num5)
      {
        numPtr2[2] = r;
        numPtr2[1] = g;
        *numPtr2 = b;
        ++num11;
        numPtr2 += stride;
      }
    }
  }

  public static unsafe void Line(BitmapData imageData, Point point1, Point point2, Color color)
  {
    int width = imageData.PixelFormat == PixelFormat.Format24bppRgb || imageData.PixelFormat == PixelFormat.Format8bppIndexed ? imageData.Width : throw new ArgumentException("Source image can be graysclae (8 bpp indexed) or color (24 bpp) image only");
    int height = imageData.Height;
    int stride = imageData.Stride;
    if (point1.X < 0 && point2.X < 0 || point1.Y < 0 && point2.Y < 0 || point1.X >= width && point2.X >= width || point1.Y >= height && point2.Y >= height)
      return;
    Global.AForge.Imaging.Drawing.CheckEndPoint(width, height, point1, ref point2);
    Global.AForge.Imaging.Drawing.CheckEndPoint(width, height, point2, ref point1);
    if (point1.X < 0 && point2.X < 0 || point1.Y < 0 && point2.Y < 0 || point1.X >= width && point2.X >= width || point1.Y >= height && point2.Y >= height)
      return;
    int x1 = point1.X;
    int y1 = point1.Y;
    int x2 = point2.X;
    int y2 = point2.Y;
    byte num1 = 0;
    if (imageData.PixelFormat == PixelFormat.Format8bppIndexed)
      num1 = (byte) (17.0 / 80.0 * (double) color.R + 0.7154 * (double) color.G + 0.0721 * (double) color.B);
    int num2 = x1;
    int num3 = x2 - num2;
    int num4 = y2 - y1;
    if (Math.Abs(num3) >= Math.Abs(num4))
    {
      float num5 = (float) num4 / (float) num3;
      int num6 = num3 > 0 ? 1 : -1;
      int num7 = num3 + num6;
      if (imageData.PixelFormat == PixelFormat.Format8bppIndexed)
      {
        for (int index = 0; index != num7; index += num6)
        {
          int num8 = x1 + index;
          int num9 = (int) ((double) y1 + (double) num5 * (double) index);
          *(sbyte*) ((IntPtr) imageData.Scan0.ToPointer() + num9 * stride + num8) = (sbyte) num1;
        }
      }
      else
      {
        for (int index = 0; index != num7; index += num6)
        {
          int num10 = x1 + index;
          int num11 = (int) ((double) y1 + (double) num5 * (double) index);
          IntPtr num12 = (IntPtr) imageData.Scan0.ToPointer() + num11 * stride + num10 * 3;
          *(sbyte*) (num12 + 2) = (sbyte) color.R;
          *(sbyte*) (num12 + 1) = (sbyte) color.G;
          *(sbyte*) num12 = (sbyte) color.B;
        }
      }
    }
    else
    {
      float num13 = (float) num3 / (float) num4;
      int num14 = num4 > 0 ? 1 : -1;
      int num15 = num4 + num14;
      if (imageData.PixelFormat == PixelFormat.Format8bppIndexed)
      {
        for (int index = 0; index != num15; index += num14)
        {
          int num16 = (int) ((double) x1 + (double) num13 * (double) index);
          int num17 = y1 + index;
          *(sbyte*) ((IntPtr) imageData.Scan0.ToPointer() + num17 * stride + num16) = (sbyte) num1;
        }
      }
      else
      {
        for (int index = 0; index != num15; index += num14)
        {
          int num18 = (int) ((double) x1 + (double) num13 * (double) index);
          int num19 = y1 + index;
          IntPtr num20 = (IntPtr) imageData.Scan0.ToPointer() + num19 * stride + num18 * 3;
          *(sbyte*) (num20 + 2) = (sbyte) color.R;
          *(sbyte*) (num20 + 1) = (sbyte) color.G;
          *(sbyte*) num20 = (sbyte) color.B;
        }
      }
    }
  }

  private static void CheckEndPoint(int width, int height, Point start, ref Point end)
  {
    if (end.X >= width)
    {
      int num1 = width - 1;
      double num2 = (double) (num1 - start.X) / (double) (end.X - start.X);
      end.Y = (int) ((double) start.Y + num2 * (double) (end.Y - start.Y));
      end.X = num1;
    }
    if (end.Y >= height)
    {
      int num3 = height - 1;
      double num4 = (double) (num3 - start.Y) / (double) (end.Y - start.Y);
      end.X = (int) ((double) start.X + num4 * (double) (end.X - start.X));
      end.Y = num3;
    }
    if (end.X < 0)
    {
      double num = (double) -start.X / (double) (end.X - start.X);
      end.Y = (int) ((double) start.Y + num * (double) (end.Y - start.Y));
      end.X = 0;
    }
    if (end.Y >= 0)
      return;
    double num5 = (double) -start.Y / (double) (end.Y - start.Y);
    end.X = (int) ((double) start.X + num5 * (double) (end.X - start.X));
    end.Y = 0;
  }
}
