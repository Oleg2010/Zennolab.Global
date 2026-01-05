// Decompiled with JetBrains decompiler
// Type: Global.WinApi.PRF_FLAGS
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.WinApi;

[Flags]
public enum PRF_FLAGS : uint
{
  PRF_CHECKVISIBLE = 1,
  PRF_CHILDREN = 2,
  PRF_CLIENT = 4,
  PRF_ERASEBKGND = 8,
  PRF_NONCLIENT = 16, // 0x00000010
  PRF_OWNED = 32, // 0x00000020
}
