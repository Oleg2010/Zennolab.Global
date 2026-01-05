// Decompiled with JetBrains decompiler
// Type: Global.WinApi.RECT
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Drawing;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.WinApi;

[StructLayout(LayoutKind.Sequential, Pack = 4)]
public struct RECT(int left, int top, int right, int bottom)
{
  public int Left = left;
  public int Top = top;
  public int Right = right;
  public int Bottom = bottom;

  public static implicit operator RECT(Rectangle rect)
  {
    return new RECT(rect.Left, rect.Top, rect.Right, rect.Bottom);
  }

  public static implicit operator Rectangle(RECT rect)
  {
    return Rectangle.FromLTRB(rect.Left, rect.Top, rect.Right, rect.Bottom);
  }

  public int Width => this.Right - this.Left;

  public int Height => this.Bottom - this.Top;
}
