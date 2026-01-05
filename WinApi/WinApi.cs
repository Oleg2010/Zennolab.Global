// Decompiled with JetBrains decompiler
// Type: Global.WinApi.WinApi
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.WinApi;

public static class WinApi
{
  public const int WS_OVERLAPPED = 0;
  public const int WS_POPUP = -2147483648 /*0x80000000*/;
  public const int WS_CHILD = 1073741824 /*0x40000000*/;
  public const int WS_MINIMIZE = 536870912 /*0x20000000*/;
  public const int WS_VISIBLE = 268435456 /*0x10000000*/;
  public const int WS_DISABLED = 134217728 /*0x08000000*/;
  public const int WS_CLIPSIBLINGS = 67108864 /*0x04000000*/;
  public const int WS_CLIPCHILDREN = 33554432 /*0x02000000*/;
  public const int WS_MAXIMIZE = 16777216 /*0x01000000*/;
  public const int WS_CAPTION = 12582912 /*0xC00000*/;
  public const int WS_BORDER = 8388608 /*0x800000*/;
  public const int WS_DLGFRAME = 4194304 /*0x400000*/;
  public const int WS_VSCROLL = 2097152 /*0x200000*/;
  public const int WS_HSCROLL = 1048576 /*0x100000*/;
  public const int WS_SYSMENU = 524288 /*0x080000*/;
  public const int WS_SIZEFRAME = 262144 /*0x040000*/;
  public const int WS_THICKFRAME = 262144 /*0x040000*/;
  public const int WS_GROUP = 131072 /*0x020000*/;
  public const int WS_TABSTOP = 65536 /*0x010000*/;
  public const int WS_MINIMIZEBOX = 131072 /*0x020000*/;
  public const int WS_MAXIMIZEBOX = 65536 /*0x010000*/;
  public const int WS_TILED = 0;
  public const int WS_ICONIC = 536870912 /*0x20000000*/;
  public const int WS_SIZEBOX = 262144 /*0x040000*/;
  public const int WS_EX_CONTROLPARENT = 65536 /*0x010000*/;
  public const int WS_EX_WINDOWEDGE = 256 /*0x0100*/;
  public const int WS_EX_NOPARENTNOTIFY = 4;
  public const int GA_ROOT = 2;
  public const int GWL_EXSTYLE = -20;
  public const int GWL_STYLE = -16;
  public const int GWL_HWNDPARENT = -8;
  public const int WM_MOUSEACTIVATE = 33;
  public const int WM_ACTIVATE = 6;
  public const int MA_ACTIVATE = 1;
  public const int WM_SETFOCUS = 7;
  public const int WM_KILLFOCUS = 8;
  public const int WM_KEYDOWN = 256 /*0x0100*/;
  public const int WM_KEYUP = 257;
  public const int WM_CHAR = 258;
  public const int WM_CONTEXTMENU = 123;
  public const int WM_ENABLE = 10;
  public const int WM_CANCELMODE = 31 /*0x1F*/;
  public const int SW_SHOWNA = 8;
  public const int WM_WINDOWPOSCHANGING = 70;
  public const int SWP_NOMOVE = 2;
  public const int SWP_NOSIZE = 1;

  public static int GetXLParam(IntPtr lparam) => Global.WinApi.WinApi.LowWord((int) lparam);

  public static int GetYLParam(IntPtr lparam) => Global.WinApi.WinApi.HighWord((int) lparam);

  public static int LowWord(int word) => word & (int) ushort.MaxValue;

  public static int HighWord(int word) => word >> 16 /*0x10*/;

  public static IntPtr LParam(int lowWord, int highWord)
  {
    return new IntPtr(highWord << 16 /*0x10*/ & -65536 | lowWord & (int) ushort.MaxValue);
  }

  public static int WParam(int lowWord, int highWord)
  {
    return highWord << 16 /*0x10*/ & -65536 | lowWord & (int) ushort.MaxValue;
  }
}
