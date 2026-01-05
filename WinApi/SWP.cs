// Decompiled with JetBrains decompiler
// Type: Global.WinApi.SWP
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.WinApi;

[Flags]
public enum SWP
{
  SWP_ASYNCWINDOWPOS = 16384, // 0x00004000
  SWP_DEFERERASE = 8192, // 0x00002000
  SWP_DRAWFRAME = 32, // 0x00000020
  SWP_FRAMECHANGED = SWP_DRAWFRAME, // 0x00000020
  SWP_HIDEWINDOW = 128, // 0x00000080
  SWP_NOACTIVATE = 16, // 0x00000010
  SWP_NOCOPYBITS = 256, // 0x00000100
  SWP_NOMOVE = 2,
  SWP_NOOWNERZORDER = 512, // 0x00000200
  SWP_NOREDRAW = 8,
  SWP_NOREPOSITION = SWP_NOOWNERZORDER, // 0x00000200
  SWP_NOSENDCHANGING = 1024, // 0x00000400
  SWP_NOSIZE = 1,
  SWP_NOZORDER = 4,
  SWP_SHOWWINDOW = 64, // 0x00000040
}
