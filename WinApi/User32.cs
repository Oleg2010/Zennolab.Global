// Decompiled with JetBrains decompiler
// Type: Global.WinApi.User32
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.WinApi.InputData;
using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;

#nullable disable
namespace Global.WinApi;

public class User32
{
  private const string dllname = "user32.dll";
  public const uint MAPVK_VK_TO_CHAR = 2;
  public const uint MAPVK_VK_TO_VSC = 0;
  public const uint MAPVK_VSC_TO_VK = 1;
  public const uint MAPVK_VSC_TO_VK_EX = 3;
  public const short SWP_NOMOVE = 2;
  public const short SWP_NOSIZE = 1;
  public const short SWP_NOZORDER = 4;
  public const int SWP_SHOWWINDOW = 64 /*0x40*/;

  [DllImport("user32.dll")]
  public static extern unsafe IntPtr BeginPaint(IntPtr hWnd, PAINTSTRUCT* lpPaint);

  [DllImport("user32.dll")]
  public static extern unsafe bool EndPaint(IntPtr hWnd, PAINTSTRUCT* lpPaint);

  [DllImport("user32.dll", SetLastError = true)]
  public static extern bool GetCursorPos(out POINT lpPoint);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern IntPtr GetCursor();

  [DllImport("user32.dll", SetLastError = true)]
  public static extern int ShowCursor(bool bShow);

  [DllImport("user32.dll")]
  public static extern bool InvalidateRect(IntPtr hWnd, ref RECT rect, bool erase);

  [DllImport("user32.dll", SetLastError = true)]
  public static extern bool SetLayeredWindowAttributes(
    IntPtr hwnd,
    uint crKey,
    byte bAlpha,
    LWA dwFlags);

  [DllImport("user32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
  public static extern IntPtr GetWindowDC(IntPtr hWnd);

  [DllImport("user32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
  public static extern IntPtr GetMessageExtraInfo();

  [DllImport("user32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
  public static extern void mouse_event(
    MOUSEEVENTF dwFlags,
    long dx,
    long dy,
    long cButtons,
    long dwExtraInfo);

  [DllImport("user32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
  private static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

  [DllImport("user32.dll", CharSet = CharSet.Ansi, SetLastError = true)]
  public static extern int SetCursorPos(int x, int y);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern IntPtr SendMessage(IntPtr hWnd, IntPtr Msg, IntPtr wParam, IntPtr lParam);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern IntPtr SendMessage(IntPtr hWnd, WindowMessages Msg, int wParam, int lParam);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern IntPtr SendMessage(
    IntPtr hWnd,
    WindowMessages Msg,
    IntPtr wParam,
    IntPtr lParam);

  [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
  private static extern uint SendInput(uint nInputs, Input[] pInputs, int cbSize);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern IntPtr PostMessage(IntPtr hWnd, IntPtr Msg, IntPtr wParam, IntPtr lParam);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern IntPtr PostMessage(IntPtr hWnd, IntPtr Msg, int wParam, int lParam);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern IntPtr PostMessage(IntPtr hWnd, WindowMessages Msg, int wParam, int lParam);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern IntPtr PostMessage(
    IntPtr hWnd,
    WindowMessages Msg,
    IntPtr wParam,
    IntPtr lParam);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern IntPtr PostMessageW(IntPtr hWnd, int Msg, int wParam, int lParam);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern IntPtr PostMessageW(IntPtr hWnd, IntPtr Msg, int wParam, int lParam);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern IntPtr CreateWindowStationA(
    [MarshalAs(UnmanagedType.LPStr)] string lpwinsta,
    uint dwFlags,
    uint dwDesiredAccess,
    ref LPSECURITY_ATTRIBUTES lpsa);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern IntPtr CreateWindowStationW(
    [MarshalAs(UnmanagedType.LPWStr)] string lpwinsta,
    uint dwFlags,
    uint dwDesiredAccess,
    ref LPSECURITY_ATTRIBUTES lpsa);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern IntPtr GetProcessWindowStation();

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern int CloseWindowStation(IntPtr hWinSta);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern int SetProcessWindowStation(IntPtr hWinSta);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern IntPtr CreateDesktop(
    string lpszDesktop,
    IntPtr lpszDevice,
    IntPtr pDevmode,
    int dwFlags,
    uint dwDesiredAccess,
    ref SECURITY_ATTRIBUTES lpsa);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern bool SwitchDesktop(IntPtr hDesktop);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern bool CloseDesktop(IntPtr handle);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern bool SetThreadDesktop(IntPtr hDesktop);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern IntPtr GetThreadDesktop(uint dwThreadId);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern IntPtr CreateWindowStation(
    [MarshalAs(UnmanagedType.LPWStr)] string name,
    [MarshalAs(UnmanagedType.U4)] uint reserved,
    [MarshalAs(UnmanagedType.U4)] uint desiredAccess,
    ref LPSECURITY_ATTRIBUTES lpsa);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern IntPtr SetCursor(IntPtr hCursor);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern uint MapVirtualKey(uint uCode, uint uMapType);

  [DllImport("user32.dll", SetLastError = true)]
  [return: MarshalAs(UnmanagedType.Bool)]
  public static extern bool GetWindowRect(IntPtr hWnd, ref RECT lpRect);

  [DllImport("user32.dll", SetLastError = true)]
  public static extern uint GetWindowThreadProcessId(IntPtr hWnd, IntPtr ProcessId);

  [DllImport("user32.dll", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
  public static extern int wsprintf([Out] StringBuilder lpOut, string lpFmt, __arglist);

  [DllImport("user32.dll")]
  public static extern int EnumWindows(User32.EnumWindowsCallBack x, IntPtr y);

  public static WindowsStyleEnum GetWindowLong(IntPtr hWnd)
  {
    return (WindowsStyleEnum) User32.GetWindowLong(hWnd, -16);
  }

  public static WindowsStyleExEnum GetWindowLongEx(IntPtr hWnd)
  {
    return (WindowsStyleExEnum) User32.GetWindowLong(hWnd, -20);
  }

  [DllImport("user32.dll", EntryPoint = "GetWindowLongA", SetLastError = true)]
  public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

  [DllImport("user32.dll", SetLastError = true)]
  public static extern bool GetWindowPlacement(IntPtr hWnd, ref WINDOWPLACEMENT lpwndpl);

  [DllImport("user32.dll", CharSet = CharSet.Unicode)]
  public static extern IntPtr FindWindowEx(
    IntPtr parentHandle,
    IntPtr childAfter,
    string lclassName,
    string windowTitle);

  [DllImport("user32.dll")]
  public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out int lpdwProcessId);

  [DllImport("user32.dll", SetLastError = true)]
  [return: MarshalAs(UnmanagedType.Bool)]
  public static extern bool GetClientRect(IntPtr hWnd, ref RECT lpRect);

  [DllImport("user32.dll")]
  public static extern IntPtr SetWindowPos(
    IntPtr hWnd,
    int hWndInsertAfter,
    int x,
    int y,
    int cx,
    int cy,
    int wFlags);

  [DllImport("user32.dll")]
  public static extern IntPtr SetWindowPos(
    IntPtr hWnd,
    SpecialWindowHandles hWndInsertAfter,
    int x,
    int y,
    int cx,
    int cy,
    SetWindowPosFlags wFlags);

  [DllImport("user32.dll")]
  public static extern int GetWindowTextW(IntPtr hWnd, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder lpString, int nMaxCount);

  [DllImport("user32.dll")]
  public static extern IntPtr GetDesktopWindow();

  [DllImport("user32.dll")]
  public static extern IntPtr GetDC(IntPtr hWnd);

  [DllImport("user32.dll")]
  public static extern bool ReleaseDC(IntPtr hWnd, IntPtr hDC);

  [DllImport("user32.dll")]
  public static extern int GetSystemMetrics(int mIndex);

  public static IntPtr SetWindowLongPtr(HandleRef hWnd, int nIndex, int dwNewLong)
  {
    return IntPtr.Size == 8 ? User32.SetWindowLongPtr64(hWnd, nIndex, dwNewLong) : new IntPtr(User32.SetWindowLong32(hWnd, nIndex, dwNewLong));
  }

  [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
  public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

  [DllImport("user32.dll", EntryPoint = "SetWindowLong")]
  private static extern int SetWindowLong32(HandleRef hWnd, int nIndex, int dwNewLong);

  [DllImport("user32.dll", EntryPoint = "SetWindowLongPtr")]
  private static extern IntPtr SetWindowLongPtr64(HandleRef hWnd, int nIndex, int dwNewLong);

  [SuppressUnmanagedCodeSecurity]
  [DllImport("user32.dll", SetLastError = true)]
  public static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

  [SuppressUnmanagedCodeSecurity]
  [DllImport("user32.dll", SetLastError = true)]
  [return: MarshalAs(UnmanagedType.Bool)]
  public static extern bool EnableWindow(IntPtr hWnd, [MarshalAs(UnmanagedType.Bool)] bool bEnable);

  [SuppressUnmanagedCodeSecurity]
  [DllImport("user32.dll", SetLastError = true)]
  public static extern IntPtr SetFocus(IntPtr hWnd);

  [SuppressUnmanagedCodeSecurity]
  [DllImport("user32.dll", SetLastError = true)]
  [return: MarshalAs(UnmanagedType.Bool)]
  public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

  [SuppressUnmanagedCodeSecurity]
  [DllImport("user32.dll", SetLastError = true)]
  public static extern uint GetMessagePos();

  [SuppressUnmanagedCodeSecurity]
  [DllImport("user32.dll", SetLastError = true)]
  public static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

  [DllImport("user32.dll", SetLastError = true)]
  public static extern bool SetWindowPos(
    IntPtr hWnd,
    IntPtr hWndInsertAfter,
    int X,
    int Y,
    int cx,
    int cy,
    SetWindowPosFlags uFlags);

  [DllImport("user32.dll", SetLastError = true)]
  [return: MarshalAs(UnmanagedType.Bool)]
  public static extern bool PrintWindow(IntPtr hwnd, IntPtr hDC, uint nFlags);

  [SuppressUnmanagedCodeSecurity]
  [DllImport("user32.dll", SetLastError = true)]
  public static extern IntPtr GetAncestor(IntPtr hWnd, uint gaFlags);

  [SuppressUnmanagedCodeSecurity]
  [DllImport("user32.dll", SetLastError = true)]
  public static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

  [SuppressUnmanagedCodeSecurity]
  [DllImport("user32.dll", SetLastError = true)]
  public static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

  [SuppressUnmanagedCodeSecurity]
  [DllImport("user32.dll", SetLastError = true)]
  public static extern bool ShowWindow(IntPtr hWnd, ShowWindowCommands nCmdShow);

  [SuppressUnmanagedCodeSecurity]
  [DllImport("user32.dll", SetLastError = true)]
  [return: MarshalAs(UnmanagedType.Bool)]
  public static extern bool SetForegroundWindow(IntPtr hWnd);

  [SuppressUnmanagedCodeSecurity]
  [DllImport("user32.dll", SetLastError = true)]
  public static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

  [SuppressUnmanagedCodeSecurity]
  [DllImport("user32.dll", SetLastError = true)]
  public static extern int GetSystemMetrics(SystemMetric smIndex);

  [DllImport("user32.dll", SetLastError = true)]
  [return: MarshalAs(UnmanagedType.Bool)]
  public static extern bool EnumChildWindows(
    IntPtr hwndParent,
    User32.EnumWindowsProc lpEnumFunc,
    IntPtr lParam);

  [DllImport("user32.dll", SetLastError = true)]
  public static extern IntPtr GetFocus();

  [DllImport("user32.dll", SetLastError = true)]
  public static extern bool GetCursorInfo(out CURSORINFO pci);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern IntPtr GetParent(IntPtr hWnd);

  [DllImport("user32.dll")]
  public static extern IntPtr GetAncestor(IntPtr hwnd, GetAncestorFlags flags);

  [DllImport("user32.dll", SetLastError = true)]
  public static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

  [DllImport("user32.dll", CharSet = CharSet.Auto)]
  public static extern IntPtr WindowFromPoint(POINT pt);

  [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
  public static extern IntPtr SendMessageTimeout(
    IntPtr hwnd,
    WindowMessages msg,
    IntPtr wParam,
    ref MINMAXINFO lParam,
    int flags,
    int uTimeout,
    out IntPtr pResult);

  [DllImport("user32.dll")]
  [return: MarshalAs(UnmanagedType.Bool)]
  public static extern bool IsWindow(IntPtr hWnd);

  public delegate bool EnumWindowsCallBack(IntPtr hWnd, IntPtr lParam);

  public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
}
