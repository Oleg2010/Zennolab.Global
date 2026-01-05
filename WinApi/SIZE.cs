// Decompiled with JetBrains decompiler
// Type: Global.WinApi.SIZE
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Drawing;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.WinApi;

[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct SIZE(int cx, int cy)
{
  public static readonly SIZE Zero = new SIZE(0, 0);
  public int cx = cx;
  public int cy = cy;

  public static implicit operator SIZE(Size size) => new SIZE(size.Width, size.Height);

  public static implicit operator Size(SIZE size) => new Size(size.cx, size.cy);
}
