// Decompiled with JetBrains decompiler
// Type: Global.AForge.Imaging.Filters.FilterAnyToAnyUsingCopyPartial
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Drawing;
using System.Drawing.Imaging;

#nullable disable
namespace Global.AForge.Imaging.Filters;

public abstract class FilterAnyToAnyUsingCopyPartial : IFilter, IInPlaceFilter, IInPlacePartialFilter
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
    int width = imageData.PixelFormat == PixelFormat.Format24bppRgb || imageData.PixelFormat == PixelFormat.Format8bppIndexed ? imageData.Width : throw new ArgumentException("The filter can be applied to graysclae (8bpp indexed) or color (24bpp) image only");
    int height = imageData.Height;
    Bitmap bitmap = imageData.PixelFormat == PixelFormat.Format24bppRgb ? new Bitmap(width, height, imageData.PixelFormat) : Global.AForge.Imaging.Image.CreateGrayscaleImage(width, height);
    BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadWrite, imageData.PixelFormat);
    this.ProcessFilter(imageData.Scan0, bitmapData, new Rectangle(0, 0, width, height));
    bitmap.UnlockBits(bitmapData);
    return bitmap;
  }

  public void ApplyInPlace(Bitmap image)
  {
    this.ApplyInPlace(image, new Rectangle(0, 0, image.Width, image.Height));
  }

  public void ApplyInPlace(BitmapData imageData)
  {
    this.ApplyInPlace(imageData, new Rectangle(0, 0, imageData.Width, imageData.Height));
  }

  public void ApplyInPlace(Bitmap image, Rectangle rect)
  {
    BitmapData bitmapData = image.LockBits(new Rectangle(0, 0, image.Width, image.Height), ImageLockMode.ReadWrite, image.PixelFormat == PixelFormat.Format8bppIndexed ? PixelFormat.Format8bppIndexed : PixelFormat.Format24bppRgb);
    this.ApplyInPlace(bitmapData, rect);
    image.UnlockBits(bitmapData);
  }

  public void ApplyInPlace(BitmapData imageData, Rectangle rect)
  {
    if (imageData.PixelFormat != PixelFormat.Format24bppRgb && imageData.PixelFormat != PixelFormat.Format8bppIndexed)
      throw new ArgumentException("The filter can be applied to graysclae (8bpp indexed) or color (24bpp) image only");
    rect.Intersect(new Rectangle(0, 0, imageData.Width, imageData.Height));
    if ((rect.Width | rect.Height) == 0)
      return;
    int num1 = imageData.Stride * imageData.Height;
    IntPtr num2 = MemoryManager.Alloc(num1);
    Win32.memcpy(num2, imageData.Scan0, num1);
    this.ProcessFilter(num2, imageData, rect);
    MemoryManager.Free(num2);
  }

  protected abstract void ProcessFilter(
    IntPtr sourceData,
    BitmapData destinationData,
    Rectangle rect);
}
