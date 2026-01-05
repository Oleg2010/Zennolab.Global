// Decompiled with JetBrains decompiler
// Type: Global.AForge.Core.SystemTools
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.AForge.Core;

public static class SystemTools
{
  public static unsafe IntPtr CopyUnmanagedMemory(IntPtr dst, IntPtr src, int count)
  {
    SystemTools.CopyUnmanagedMemory((byte*) dst.ToPointer(), (byte*) src.ToPointer(), count);
    return dst;
  }

  public static unsafe byte* CopyUnmanagedMemory(byte* dst, byte* src, int count)
  {
    return SystemTools.memcpy(dst, src, count);
  }

  public static unsafe IntPtr SetUnmanagedMemory(IntPtr dst, int filler, int count)
  {
    SystemTools.SetUnmanagedMemory((byte*) dst.ToPointer(), filler, count);
    return dst;
  }

  public static unsafe byte* SetUnmanagedMemory(byte* dst, int filler, int count)
  {
    return SystemTools.memset(dst, filler, count);
  }

  [DllImport("ntdll.dll", CallingConvention = CallingConvention.Cdecl)]
  private static extern unsafe byte* memcpy(byte* dst, byte* src, int count);

  [DllImport("ntdll.dll", CallingConvention = CallingConvention.Cdecl)]
  private static extern unsafe byte* memset(byte* dst, int filler, int count);
}
