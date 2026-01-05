// Decompiled with JetBrains decompiler
// Type: Global.AForge.Win32
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.AForge;

public class Win32
{
  private Win32()
  {
  }

  [DllImport("kernel32.dll", CallingConvention = CallingConvention.Cdecl)]
  public static extern IntPtr LocalAlloc([MarshalAs(UnmanagedType.I4), In] Win32.MemoryFlags flags, int size);

  [DllImport("kernel32.dll", CallingConvention = CallingConvention.Cdecl)]
  public static extern IntPtr LocalFree(IntPtr memBlock);

  [DllImport("ntdll.dll", CallingConvention = CallingConvention.Cdecl)]
  public static extern IntPtr memcpy(IntPtr dst, IntPtr src, int count);

  [DllImport("ntdll.dll", CallingConvention = CallingConvention.Cdecl)]
  public static extern unsafe byte* memcpy(byte* dst, byte* src, int count);

  [DllImport("ntdll.dll", CallingConvention = CallingConvention.Cdecl)]
  public static extern int memcpy(int dst, int src, int count);

  [DllImport("ntdll.dll", CallingConvention = CallingConvention.Cdecl)]
  public static extern IntPtr memset(IntPtr dst, int filler, int count);

  [DllImport("ntdll.dll", CallingConvention = CallingConvention.Cdecl)]
  public static extern unsafe byte* memset(byte* dst, int filler, int count);

  [Flags]
  public enum MemoryFlags
  {
    Fixed = 0,
    ZeroInit = 64, // 0x00000040
  }
}
