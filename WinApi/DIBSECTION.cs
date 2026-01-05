// Decompiled with JetBrains decompiler
// Type: Global.WinApi.DIBSECTION
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.WinApi;

[CLSCompliant(false)]
[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct DIBSECTION
{
  public BITMAP dsBm;
  public BITMAPINFOHEADER dsBmih;
  public uint dsBitfields0;
  public uint dsBitfields1;
  public uint dsBitfields2;
  public uint dsBitfields3;
  public IntPtr dshSection;
  public uint dsOffset;
}
