// Decompiled with JetBrains decompiler
// Type: Global.WinApi.GlobalMemoryFlags
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.WinApi;

[Flags]
public enum GlobalMemoryFlags : uint
{
  GMEM_FIXED = 0,
  GMEM_MOVEABLE = 2,
  GMEM_ZEROINIT = 64, // 0x00000040
  GMEM_MODIFY = 128, // 0x00000080
  GMEM_VALID_FLAGS = 32626, // 0x00007F72
  GMEM_INVALID_HANDLE = 32768, // 0x00008000
  GHND = GMEM_ZEROINIT | GMEM_MOVEABLE, // 0x00000042
  GPTR = GMEM_ZEROINIT, // 0x00000040
  GMEM_DDESHARE = 8192, // 0x00002000
  GMEM_DISCARDABLE = 256, // 0x00000100
  GMEM_LOWER = 4096, // 0x00001000
  GMEM_NOCOMPACT = 16, // 0x00000010
  GMEM_NODISCARD = 32, // 0x00000020
  GMEM_NOT_BANKED = GMEM_LOWER, // 0x00001000
  GMEM_NOTIFY = 16384, // 0x00004000
  GMEM_SHARE = GMEM_DDESHARE, // 0x00002000
}
