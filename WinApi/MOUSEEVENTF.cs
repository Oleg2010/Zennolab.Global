// Decompiled with JetBrains decompiler
// Type: Global.WinApi.MOUSEEVENTF
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.WinApi;

[Flags]
public enum MOUSEEVENTF : uint
{
  MOUSEEVENTF_MOVE = 1,
  MOUSEEVENTF_LEFTDOWN = 2,
  MOUSEEVENTF_LEFTUP = 4,
  MOUSEEVENTF_RIGHTDOWN = 8,
  MOUSEEVENTF_RIGHTUP = 16, // 0x00000010
  MOUSEEVENTF_MIDDLEDOWN = 32, // 0x00000020
  MOUSEEVENTF_MIDDLEUP = 64, // 0x00000040
  MOUSEEVENTF_ABSOLUTE = 32768, // 0x00008000
}
