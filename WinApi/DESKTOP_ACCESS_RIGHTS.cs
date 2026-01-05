// Decompiled with JetBrains decompiler
// Type: Global.WinApi.DESKTOP_ACCESS_RIGHTS
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.WinApi;

public enum DESKTOP_ACCESS_RIGHTS : uint
{
  DESKTOP_NONE = 0,
  DESKTOP_READOBJECTS = 1,
  DESKTOP_CREATEWINDOW = 2,
  DESKTOP_CREATEMENU = 4,
  DESKTOP_HOOKCONTROL = 8,
  DESKTOP_JOURNALRECORD = 16, // 0x00000010
  DESKTOP_JOURNALPLAYBACK = 32, // 0x00000020
  DESKTOP_ENUMERATE = 64, // 0x00000040
  DESKTOP_WRITEOBJECTS = 128, // 0x00000080
  DESKTOP_SWITCHDESKTOP = 256, // 0x00000100
  GENERIC_ALL = 983551, // 0x000F01FF
}
