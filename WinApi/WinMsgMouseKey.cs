// Decompiled with JetBrains decompiler
// Type: Global.WinApi.WinMsgMouseKey
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.WinApi;

[Flags]
public enum WinMsgMouseKey
{
  MK_NONE = 0,
  MK_LBUTTON = 1,
  MK_RBUTTON = 2,
  MK_SHIFT = 4,
  MK_CONTROL = 8,
  MK_MBUTTON = 16, // 0x00000010
  MK_XBUTTON1 = 32, // 0x00000020
  MK_XBUTTON2 = 64, // 0x00000040
}
