// Decompiled with JetBrains decompiler
// Type: Global.WinApi.WINDOWS_STATION_ACCESS_MASK
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.WinApi;

[Flags]
public enum WINDOWS_STATION_ACCESS_MASK : uint
{
  WINSTA_NONE = 0,
  WINSTA_ENUMDESKTOPS = 1,
  WINSTA_READATTRIBUTES = 2,
  WINSTA_ACCESSCLIPBOARD = 4,
  WINSTA_CREATEDESKTOP = 8,
  WINSTA_WRITEATTRIBUTES = 16, // 0x00000010
  WINSTA_ACCESSGLOBALATOMS = 32, // 0x00000020
  WINSTA_EXITWINDOWS = 64, // 0x00000040
  WINSTA_ENUMERATE = 256, // 0x00000100
  WINSTA_READSCREEN = 512, // 0x00000200
}
