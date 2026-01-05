// Decompiled with JetBrains decompiler
// Type: Global.AForge.Imaging.Filters.Grayscale
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Drawing.Imaging;

#nullable disable
namespace Global.AForge.Imaging.Filters;

public class Grayscale : FilterColorToGray
{
  private double _cr;
  private double _cg;
  private double _cb;

  public Grayscale(double cr, double cg, double cb)
  {
    this._cr = cr;
    this._cg = cg;
    this._cb = cb;
  }

  protected override unsafe void ProcessFilter(BitmapData sourceData, BitmapData destinationData)
  {
    int width = sourceData.Width;
    int height = sourceData.Height;
    int num1 = sourceData.Stride - width * 3;
    int num2 = destinationData.Stride - width;
    byte* pointer1 = (byte*) sourceData.Scan0.ToPointer();
    byte* pointer2 = (byte*) destinationData.Scan0.ToPointer();
    for (int index = 0; index < height; ++index)
    {
      int num3 = 0;
      while (num3 < width)
      {
        *pointer2 = (byte) (this._cr * (double) pointer1[2] + this._cg * (double) pointer1[1] + this._cb * (double) *pointer1);
        ++num3;
        pointer1 += 3;
        ++pointer2;
      }
      pointer1 += num1;
      pointer2 += num2;
    }
  }
}
