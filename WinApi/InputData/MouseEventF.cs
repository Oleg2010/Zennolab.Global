// Decompiled with JetBrains decompiler
// Type: Global.WinApi.InputData.MouseEventF
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.WinApi.InputData;

[Flags]
public enum MouseEventF
{
  Absolute = 32768, // 0x00008000
  HWheel = 4096, // 0x00001000
  Move = 1,
  MoveNoCoalesce = 8192, // 0x00002000
  LeftDown = 2,
  LeftUp = 4,
  RightDown = 8,
  RightUp = 16, // 0x00000010
  MiddleDown = 32, // 0x00000020
  MiddleUp = 64, // 0x00000040
  VirtualDesk = 16384, // 0x00004000
  Wheel = 2048, // 0x00000800
  XDown = 128, // 0x00000080
  XUp = 256, // 0x00000100
}
