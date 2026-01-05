// Decompiled with JetBrains decompiler
// Type: Global.WinApi.WindowsExtension
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Text;

#nullable disable
namespace Global.WinApi;

public class WindowsExtension
{
  public static void MoveAllWindowToShadow(List<int> processes)
  {
    foreach (IntPtr hWnd in WindowsExtension.GetAllWindowsFromProcessID(processes))
    {
      RECT lpRect = new RECT();
      if (User32.GetWindowRect(hWnd, ref lpRect) && lpRect.Left >= 0)
      {
        StringBuilder lpString = new StringBuilder();
        User32.GetWindowTextW(hWnd, lpString, lpString.Capacity);
        lpString.ToString();
        int cx = lpRect.Right - lpRect.Left;
        int cy = lpRect.Bottom = lpRect.Top;
        if (cx != 0 && cy != 0)
        {
          int x = -5000;
          int y = -5000;
          User32.SetWindowPos(hWnd, SpecialWindowHandles.HWND_TOP, x, y, cx, cy, SetWindowPosFlags.IgnoreZOrder | SetWindowPosFlags.ShowWindow);
        }
      }
    }
  }

  public static List<IntPtr> GetAllWindowsFromProcessID(int dwProcessID)
  {
    return WindowsExtension.GetAllWindowsFromProcessID(new List<int>()
    {
      dwProcessID
    });
  }

  public static List<IntPtr> GetAllWindowsFromProcessID(List<int> dwProcessIDList)
  {
    List<IntPtr> windowsFromProcessId = new List<IntPtr>();
    IntPtr num = IntPtr.Zero;
    do
    {
      num = User32.FindWindowEx(IntPtr.Zero, num, (string) null, (string) null);
      int lpdwProcessId;
      int windowThreadProcessId = (int) User32.GetWindowThreadProcessId(num, out lpdwProcessId);
      if (dwProcessIDList.IndexOf(lpdwProcessId) >= 0)
        windowsFromProcessId.Add(num);
    }
    while (!IntPtr.Zero.Equals((object) num));
    return windowsFromProcessId;
  }
}
