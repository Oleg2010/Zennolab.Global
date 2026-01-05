// Decompiled with JetBrains decompiler
// Type: Global.WinApi.IVirtualDesktopManager
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security;

#nullable disable
namespace Global.WinApi;

[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
[Guid("a5cd92ff-29be-454c-8d04-d82879fb3f1b")]
[SuppressUnmanagedCodeSecurity]
[ComImport]
public interface IVirtualDesktopManager
{
  [MethodImpl(MethodImplOptions.PreserveSig)]
  int IsWindowOnCurrentVirtualDesktop([In] IntPtr TopLevelWindow, out int OnCurrentDesktop);

  [MethodImpl(MethodImplOptions.PreserveSig)]
  int GetWindowDesktopId([In] IntPtr TopLevelWindow, out Guid CurrentDesktop);

  [MethodImpl(MethodImplOptions.PreserveSig)]
  int MoveWindowToDesktop([In] IntPtr TopLevelWindow, [MarshalAs(UnmanagedType.LPStruct), In] Guid CurrentDesktop);
}
