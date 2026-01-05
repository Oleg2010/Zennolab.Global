// Decompiled with JetBrains decompiler
// Type: Global.WinApi.Msimg32
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.WinApi;

public class Msimg32
{
  public const string libName = "msimg32.dll";

  [DllImport("msimg32.dll")]
  public static extern bool TransparentBlt(
    IntPtr DC,
    int p2,
    int p3,
    int p4,
    int p5,
    IntPtr DC6,
    int p7,
    int p8,
    int p9,
    int p10,
    int p11);
}
