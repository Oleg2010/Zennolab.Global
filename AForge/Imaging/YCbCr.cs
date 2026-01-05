// Decompiled with JetBrains decompiler
// Type: Global.AForge.Imaging.YCbCr
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.AForge.Imaging;

public class YCbCr
{
  public const short YIndex = 0;
  public const short CbIndex = 1;
  public const short CrIndex = 2;
  public double Y;
  public double Cb;
  public double Cr;

  public YCbCr()
  {
  }

  public YCbCr(double y, double cb, double cr)
  {
    this.Y = Math.Max(0.0, Math.Min(1.0, y));
    this.Cb = Math.Max(-0.5, Math.Min(0.5, cb));
    this.Cr = Math.Max(-0.5, Math.Min(0.5, cr));
  }
}
