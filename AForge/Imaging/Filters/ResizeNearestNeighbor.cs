// Decompiled with JetBrains decompiler
// Type: Global.AForge.Imaging.Filters.ResizeNearestNeighbor
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Drawing.Imaging;

#nullable disable
namespace Global.AForge.Imaging.Filters;

public class ResizeNearestNeighbor(int newWidth, int newHeight) : FilterResize(newWidth, newHeight)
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
    for (int index1 = 0; index1 < this._newHeight; ++index1)
    {
      int num5 = (int) ((double) index1 * num4);
      for (int index2 = 0; index2 < this._newWidth; ++index2)
      {
        int num6 = (int) ((double) index2 * num3);
        byte* numPtr = pointer1 + num5 * stride + num6 * num1;
        int num7 = 0;
        while (num7 < num1)
        {
          *pointer2 = *numPtr;
          ++num7;
          ++pointer2;
          ++numPtr;
        }
      }
      pointer2 += num2;
    }
  }
}
