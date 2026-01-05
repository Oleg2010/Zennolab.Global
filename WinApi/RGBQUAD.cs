// Decompiled with JetBrains decompiler
// Type: Global.WinApi.RGBQUAD
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Drawing;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.WinApi;

[CLSCompliant(false)]
[StructLayout(LayoutKind.Explicit)]
public struct RGBQUAD
{
  [FieldOffset(0)]
  public uint rgbValue;
  [FieldOffset(0)]
  public byte rgbBlue;
  [FieldOffset(1)]
  public byte rgbGreen;
  [FieldOffset(2)]
  public byte rgbRed;
  [FieldOffset(3)]
  public byte rgbReserved;

  public RGBQUAD(uint rgbValue)
  {
    this.rgbBlue = (byte) 0;
    this.rgbGreen = (byte) 0;
    this.rgbRed = (byte) 0;
    this.rgbReserved = (byte) 0;
    this.rgbValue = rgbValue;
  }

  public RGBQUAD(byte rgbRed, byte rgbGreen, byte rgbBlue, byte rgbReserved)
  {
    this.rgbValue = 0U;
    this.rgbBlue = rgbBlue;
    this.rgbGreen = rgbGreen;
    this.rgbRed = rgbRed;
    this.rgbReserved = rgbReserved;
  }

  public static implicit operator uint(RGBQUAD rgb) => rgb.rgbValue;

  public static implicit operator RGBQUAD(uint rgb) => new RGBQUAD(rgb);

  public static implicit operator Color(RGBQUAD rgb)
  {
    return Color.FromArgb((int) rgb.rgbReserved, (int) rgb.rgbRed, (int) rgb.rgbGreen, (int) rgb.rgbBlue);
  }

  public static implicit operator RGBQUAD(Color color)
  {
    return new RGBQUAD(color.R, color.G, color.B, color.A);
  }
}
