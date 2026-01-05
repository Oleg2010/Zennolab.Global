// Decompiled with JetBrains decompiler
// Type: Global.WinApi.HookType
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.WinApi;

public enum HookType
{
  WH_MSGFILTER = -1, // 0xFFFFFFFF
  WH_JOURNALRECORD = 0,
  WH_JOURNALPLAYBACK = 1,
  WH_KEYBOARD = 2,
  WH_GETMESSAGE = 3,
  WH_CALLWNDPROC = 4,
  WH_CBT = 5,
  WH_SYSMSGFILTER = 6,
  WH_MOUSE = 7,
  WH_HARDWARE = 8,
  WH_DEBUG = 9,
  WH_SHELL = 10, // 0x0000000A
  WH_FOREGROUNDIDLE = 11, // 0x0000000B
  WH_CALLWNDPROCRET = 12, // 0x0000000C
  WH_KEYBOARD_LL = 13, // 0x0000000D
  WH_MOUSE_LL = 14, // 0x0000000E
}
