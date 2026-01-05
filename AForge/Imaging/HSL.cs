// Decompiled with JetBrains decompiler
// Type: Global.AForge.Imaging.HSL
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.AForge.Imaging;

public class HSL
{
  public int Hue;
  public double Saturation;
  public double Luminance;

  public HSL()
  {
  }

  public HSL(int hue, double saturation, double luminance)
  {
    this.Hue = hue;
    this.Saturation = saturation;
    this.Luminance = luminance;
  }
}
