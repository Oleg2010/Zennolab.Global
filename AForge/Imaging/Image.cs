// Decompiled with JetBrains decompiler
// Type: Global.AForge.Imaging.Image
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Drawing;
using System.Drawing.Imaging;

#nullable disable
namespace Global.AForge.Imaging;

public sealed class Image
{
  private Image()
  {
  }

  public static bool IsGrayscale(Bitmap image)
  {
    bool flag = false;
    if (image.PixelFormat == PixelFormat.Format8bppIndexed)
    {
      flag = true;
      ColorPalette palette = image.Palette;
      for (int index = 0; index < 256 /*0x0100*/; ++index)
      {
        Color entry = palette.Entries[index];
        if ((int) entry.R != index || (int) entry.G != index || (int) entry.B != index)
        {
          flag = false;
          break;
        }
      }
    }
    return flag;
  }

  public static Bitmap CreateGrayscaleImage(int width, int height)
  {
    Bitmap image = new Bitmap(width, height, PixelFormat.Format8bppIndexed);
    Image.SetGrayscalePalette(image);
    return image;
  }

  public static void SetGrayscalePalette(Bitmap image)
  {
    ColorPalette colorPalette = image.PixelFormat == PixelFormat.Format8bppIndexed ? image.Palette : throw new ArgumentException();
    for (int index = 0; index < 256 /*0x0100*/; ++index)
      colorPalette.Entries[index] = Color.FromArgb(index, index, index);
    image.Palette = colorPalette;
  }

  public static Bitmap Clone(Bitmap source, PixelFormat format)
  {
    if (source.PixelFormat == format)
      return Image.Clone(source);
    int width = source.Width;
    int height = source.Height;
    Bitmap bitmap = new Bitmap(width, height, format);
    Graphics graphics = Graphics.FromImage((System.Drawing.Image) bitmap);
    graphics.DrawImage((System.Drawing.Image) source, 0, 0, width, height);
    graphics.Dispose();
    return bitmap;
  }

  public static Bitmap Clone(Bitmap source)
  {
    BitmapData bitmapData = source.LockBits(new Rectangle(0, 0, source.Width, source.Height), ImageLockMode.ReadOnly, source.PixelFormat);
    Bitmap bitmap = Image.Clone(bitmapData);
    source.UnlockBits(bitmapData);
    if (source.PixelFormat == PixelFormat.Format1bppIndexed || source.PixelFormat == PixelFormat.Format4bppIndexed || source.PixelFormat == PixelFormat.Format8bppIndexed || source.PixelFormat == PixelFormat.Indexed)
    {
      ColorPalette palette1 = source.Palette;
      ColorPalette palette2 = bitmap.Palette;
      int length = palette1.Entries.Length;
      for (int index = 0; index < length; ++index)
        palette2.Entries[index] = palette1.Entries[index];
      bitmap.Palette = palette2;
    }
    return bitmap;
  }

  public static Bitmap Clone(BitmapData sourceData)
  {
    int width = sourceData.Width;
    int height = sourceData.Height;
    Bitmap bitmap = new Bitmap(width, height, sourceData.PixelFormat);
    BitmapData bitmapdata = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadWrite, bitmap.PixelFormat);
    Win32.memcpy(bitmapdata.Scan0, sourceData.Scan0, height * sourceData.Stride);
    bitmap.UnlockBits(bitmapdata);
    return bitmap;
  }

  public static void FormatImage(ref Bitmap image)
  {
    if (image.PixelFormat == PixelFormat.Format24bppRgb || Image.IsGrayscale(image))
      return;
    Bitmap source = image;
    image = Image.Clone(source, PixelFormat.Format24bppRgb);
    source.Dispose();
  }
}
