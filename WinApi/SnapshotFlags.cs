// Decompiled with JetBrains decompiler
// Type: Global.WinApi.SnapshotFlags
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.WinApi;

[Flags]
public enum SnapshotFlags : uint
{
  HeapList = 1,
  Process = 2,
  Thread = 4,
  Module = 8,
  Module32 = 16, // 0x00000010
  All = Module | Thread | Process | HeapList, // 0x0000000F
  Inherit = 2147483648, // 0x80000000
  NoHeaps = 1073741824, // 0x40000000
}
