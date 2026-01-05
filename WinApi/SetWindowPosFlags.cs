// Decompiled with JetBrains decompiler
// Type: Global.WinApi.SetWindowPosFlags
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.WinApi;

[Flags]
public enum SetWindowPosFlags : uint
{
  AsynchronousWindowPosition = 16384, // 0x00004000
  DeferErase = 8192, // 0x00002000
  DrawFrame = 32, // 0x00000020
  FrameChanged = DrawFrame, // 0x00000020
  HideWindow = 128, // 0x00000080
  DoNotActivate = 16, // 0x00000010
  DoNotCopyBits = 256, // 0x00000100
  IgnoreMove = 2,
  DoNotChangeOwnerZOrder = 512, // 0x00000200
  DoNotRedraw = 8,
  DoNotReposition = DoNotChangeOwnerZOrder, // 0x00000200
  DoNotSendChangingEvent = 1024, // 0x00000400
  IgnoreResize = 1,
  IgnoreZOrder = 4,
  ShowWindow = 64, // 0x00000040
}
