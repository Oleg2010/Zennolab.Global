// Decompiled with JetBrains decompiler
// Type: Global.WinApi.BITMAPINFOHEADER
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.WinApi;

[CLSCompliant(false)]
[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct BITMAPINFOHEADER
{
  public uint biSize;
  public int biWidth;
  public int biHeight;
  public ushort biPlanes;
  public ushort biBitCount;
  public BitmapCompressionMode biCompression;
  public uint biSizeImage;
  public int biXPelsPerMeter;
  public int biYPelsPerMeter;
  public uint biClrUsed;
  public uint biClrImportant;
  public static readonly int Size = Marshal.SizeOf(typeof (BITMAPINFOHEADER));
}
