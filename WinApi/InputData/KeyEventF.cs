// Decompiled with JetBrains decompiler
// Type: Global.WinApi.InputData.KeyEventF
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.WinApi.InputData;

[Flags]
public enum KeyEventF
{
  KeyDown = 0,
  ExtendedKey = 1,
  KeyUp = 2,
  Unicode = 4,
  Scancode = 8,
}
