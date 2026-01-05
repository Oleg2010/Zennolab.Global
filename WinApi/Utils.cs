// Decompiled with JetBrains decompiler
// Type: Global.WinApi.Utils
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Drawing;

#nullable disable
namespace Global.WinApi;

public static class Utils
{
  public static IntPtr MakeWParam(
    int direction,
    float multiplier,
    WinMsgMouseKey button,
    int mouseWheelScrollDelta = 0)
  {
    return (IntPtr) (((int) ((double) mouseWheelScrollDelta * (double) multiplier) << 16 /*0x10*/) * Math.Sign(direction) | (int) (ushort) button);
  }

  public static WinMsgMouseKey GetKeyFormWParam(IntPtr wparam)
  {
    return (WinMsgMouseKey) (wparam.ToInt64() & (long) ushort.MaxValue);
  }

  public static int GetLParams(Point point) => Utils.GetLParams(point.X, point.Y);

  public static int GetLParams(int x, int y) => y << 16 /*0x10*/ | x & (int) ushort.MaxValue;

  public static Point GetCoordsFromLParam(int lparam)
  {
    return new Point((int) (short) lparam, lparam >> 16 /*0x10*/);
  }
}
