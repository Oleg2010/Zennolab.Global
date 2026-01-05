// Decompiled with JetBrains decompiler
// Type: Global.AForge.Imaging.Filters.FilterColorToGray
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Drawing;
using System.Drawing.Imaging;

#nullable disable
namespace Global.AForge.Imaging.Filters;

public abstract class FilterColorToGray : IFilter
{
  public Bitmap Apply(Bitmap image)
  {
    BitmapData bitmapData = image.LockBits(new Rectangle(0, 0, image.Width, image.Height), ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
    Bitmap bitmap = this.Apply(bitmapData);
    image.UnlockBits(bitmapData);
    return bitmap;
  }

  public Bitmap Apply(BitmapData imageData)
  {
    int width = imageData.PixelFormat == PixelFormat.Format24bppRgb ? imageData.Width : throw new ArgumentException();
    int height = imageData.Height;
    Bitmap grayscaleImage = Global.AForge.Imaging.Image.CreateGrayscaleImage(width, height);
    BitmapData bitmapData = grayscaleImage.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadWrite, PixelFormat.Format8bppIndexed);
    this.ProcessFilter(imageData, bitmapData);
    grayscaleImage.UnlockBits(bitmapData);
    return grayscaleImage;
  }

  protected abstract void ProcessFilter(BitmapData sourceData, BitmapData destinationData);
}
