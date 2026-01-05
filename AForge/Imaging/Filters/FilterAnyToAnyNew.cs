// Decompiled with JetBrains decompiler
// Type: Global.AForge.Imaging.Filters.FilterAnyToAnyNew
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Drawing;
using System.Drawing.Imaging;

#nullable disable
namespace Global.AForge.Imaging.Filters;

public abstract class FilterAnyToAnyNew : IFilter
{
  public Bitmap Apply(Bitmap image)
  {
    BitmapData bitmapData = image.LockBits(new Rectangle(0, 0, image.Width, image.Height), ImageLockMode.ReadOnly, image.PixelFormat == PixelFormat.Format8bppIndexed ? PixelFormat.Format8bppIndexed : PixelFormat.Format24bppRgb);
    Bitmap bitmap = this.Apply(bitmapData);
    image.UnlockBits(bitmapData);
    return bitmap;
  }

  public Bitmap Apply(BitmapData imageData)
  {
    Size size = imageData.PixelFormat == PixelFormat.Format24bppRgb || imageData.PixelFormat == PixelFormat.Format8bppIndexed ? this.CalculateNewImageSize(imageData) : throw new ArgumentException("The filter can be applied to graysclae (8bpp indexed) or color (24bpp) image only");
    Bitmap bitmap = imageData.PixelFormat == PixelFormat.Format24bppRgb ? new Bitmap(size.Width, size.Height, imageData.PixelFormat) : Global.AForge.Imaging.Image.CreateGrayscaleImage(size.Width, size.Height);
    BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, size.Width, size.Height), ImageLockMode.ReadWrite, imageData.PixelFormat);
    this.ProcessFilter(imageData, bitmapData);
    bitmap.UnlockBits(bitmapData);
    return bitmap;
  }

  protected abstract Size CalculateNewImageSize(BitmapData sourceData);

  protected abstract void ProcessFilter(BitmapData sourceData, BitmapData destinationData);
}
