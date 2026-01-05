// Decompiled with JetBrains decompiler
// Type: Global.AForge.Imaging.RGB
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Drawing;

#nullable disable
namespace Global.AForge.Imaging;

public class RGB
{
  public const short R = 2;
  public const short G = 1;
  public const short B = 0;
  public byte Red;
  public byte Green;
  public byte Blue;

  public Color Color
  {
    get => Color.FromArgb((int) this.Red, (int) this.Green, (int) this.Blue);
    set
    {
      this.Red = value.R;
      this.Green = value.G;
      this.Blue = value.B;
    }
  }

  public RGB()
  {
  }

  public RGB(byte red, byte green, byte blue)
  {
    this.Red = red;
    this.Green = green;
    this.Blue = blue;
  }

  public RGB(Color color)
  {
    this.Red = color.R;
    this.Green = color.G;
    this.Blue = color.B;
  }
}
