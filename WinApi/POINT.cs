// Decompiled with JetBrains decompiler
// Type: Global.WinApi.POINT
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Drawing;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.WinApi;

[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct POINT(int x, int y)
{
  public static readonly POINT Zero = new POINT(0, 0);
  public int x = x;
  public int y = y;

  public static implicit operator POINT(Point point) => new POINT(point.X, point.Y);

  public static implicit operator Point(POINT point) => new Point(point.x, point.y);
}
