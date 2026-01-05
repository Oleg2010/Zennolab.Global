// Decompiled with JetBrains decompiler
// Type: Global.WinApi.STARTF
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.WinApi;

[Flags]
public enum STARTF : uint
{
  STARTF_USESHOWWINDOW = 1,
  STARTF_USESIZE = 2,
  STARTF_USEPOSITION = 4,
  STARTF_USECOUNTCHARS = 8,
  STARTF_USEFILLATTRIBUTE = 16, // 0x00000010
  STARTF_RUNFULLSCREEN = 32, // 0x00000020
  STARTF_FORCEONFEEDBACK = 64, // 0x00000040
  STARTF_FORCEOFFFEEDBACK = 128, // 0x00000080
  STARTF_USESTDHANDLES = 256, // 0x00000100
}
