// Decompiled with JetBrains decompiler
// Type: Global.WinApi.VirtualDesktopManager
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.WinApi;

public class VirtualDesktopManager
{
  private CVirtualDesktopManager cmanager;
  private IVirtualDesktopManager manager;

  public VirtualDesktopManager()
  {
    this.cmanager = new CVirtualDesktopManager();
    this.manager = (IVirtualDesktopManager) this.cmanager;
  }

  ~VirtualDesktopManager()
  {
    this.manager = (IVirtualDesktopManager) null;
    this.cmanager = (CVirtualDesktopManager) null;
  }

  public bool IsWindowOnCurrentVirtualDesktop(IntPtr TopLevelWindow)
  {
    int OnCurrentDesktop;
    int errorCode;
    if ((errorCode = this.manager.IsWindowOnCurrentVirtualDesktop(TopLevelWindow, out OnCurrentDesktop)) != 0)
      Marshal.ThrowExceptionForHR(errorCode);
    return OnCurrentDesktop != 0;
  }

  public Guid GetWindowDesktopId(IntPtr TopLevelWindow)
  {
    Guid CurrentDesktop;
    int windowDesktopId;
    if ((windowDesktopId = this.manager.GetWindowDesktopId(TopLevelWindow, out CurrentDesktop)) != 0)
      Marshal.ThrowExceptionForHR(windowDesktopId);
    return CurrentDesktop;
  }

  public void MoveWindowToDesktop(IntPtr TopLevelWindow, Guid CurrentDesktop)
  {
    int desktop;
    if ((desktop = this.manager.MoveWindowToDesktop(TopLevelWindow, CurrentDesktop)) == 0)
      return;
    Marshal.ThrowExceptionForHR(desktop);
  }
}
