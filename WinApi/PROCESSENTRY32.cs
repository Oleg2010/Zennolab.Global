// Decompiled with JetBrains decompiler
// Type: Global.WinApi.PROCESSENTRY32
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.WinApi;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
public struct PROCESSENTRY32
{
  private const int MAX_PATH = 260;
  internal uint dwSize;
  internal uint cntUsage;
  internal uint th32ProcessID;
  internal IntPtr th32DefaultHeapID;
  internal uint th32ModuleID;
  internal uint cntThreads;
  internal uint th32ParentProcessID;
  internal int pcPriClassBase;
  internal uint dwFlags;
  [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
  internal string szExeFile;
}
