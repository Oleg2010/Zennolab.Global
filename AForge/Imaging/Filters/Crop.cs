// Decompiled with JetBrains decompiler
// Type: Global.AForge.Imaging.Filters.Crop
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Drawing;
using System.Drawing.Imaging;

#nullable disable
namespace Global.AForge.Imaging.Filters;

public class Crop : FilterAnyToAnyNew
{
  private Rectangle _rect;

  public Rectangle Rectangle
  {
    get => this._rect;
    set => this._rect = value;
  }

  public Crop(Rectangle rect) => this._rect = rect;

  protected override Size CalculateNewImageSize(BitmapData sourceData)
  {
    return new Size(this._rect.Width, this._rect.Height);
  }

  protected override unsafe void ProcessFilter(BitmapData sourceData, BitmapData destinationData)
  {
    int width = sourceData.Width;
    int height = sourceData.Height;
    int num1 = Math.Max(0, Math.Min(width - 1, this._rect.Left));
    int num2 = Math.Max(0, Math.Min(height - 1, this._rect.Top));
    int num3 = Math.Min(width - 1, num1 + this._rect.Width - 1 + (this._rect.Left < 0 ? this._rect.Left : 0));
    int num4 = Math.Min(height - 1, num2 + this._rect.Height - 1 + (this._rect.Top < 0 ? this._rect.Top : 0));
    int num5 = num1;
    int num6 = num3 - num5 + 1;
    int stride1 = sourceData.Stride;
    int stride2 = destinationData.Stride;
    int num7 = sourceData.PixelFormat == PixelFormat.Format8bppIndexed ? 1 : 3;
    int num8 = num7;
    int count = num6 * num8;
    byte* src = (byte*) ((IntPtr) sourceData.Scan0.ToPointer() + num2 * stride1 + num1 * num7);
    byte* pointer = (byte*) destinationData.Scan0.ToPointer();
    for (int index = num2; index <= num4; ++index)
    {
      Win32.memcpy(pointer, src, count);
      src += stride1;
      pointer += stride2;
    }
  }
}
