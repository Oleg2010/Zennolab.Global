// Decompiled with JetBrains decompiler
// Type: Global.WinApi.HWND
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.WinApi;

public static class HWND
{
  public static readonly IntPtr NoTopMost = new IntPtr(-2);
  public static readonly IntPtr TopMost = new IntPtr(-1);
  public static readonly IntPtr Top = new IntPtr(0);
  public static readonly IntPtr Bottom = new IntPtr(1);
}
