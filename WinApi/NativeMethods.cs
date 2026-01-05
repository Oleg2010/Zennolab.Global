// Decompiled with JetBrains decompiler
// Type: Global.WinApi.NativeMethods
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading;

#nullable disable
namespace Global.WinApi;

public static class NativeMethods
{
  public const uint CWF_CREATE_ONLY = 1;
  public static uint STARTF_USESHOWWINDOW = 1;
  public static uint STARTF_USESTDHANDLES = 256 /*0x0100*/;
  public static uint STARTF_FORCEONFEEDBACK = 64 /*0x40*/;
  public static short SW_SHOW = 5;
  public static short SW_HIDE = 0;
  public static int STD_OUTPUT_HANDLE = -11;
  public static int HANDLE_FLAG_INHERIT = 1;
  public static uint GENERIC_READ = 2147483648 /*0x80000000*/;
  public static uint FILE_ATTRIBUTE_READONLY = 1;
  public static uint FILE_ATTRIBUTE_NORMAL = 128 /*0x80*/;
  public static int OPEN_EXISTING = 3;
  public static uint CREATE_NEW_CONSOLE = 16 /*0x10*/;
  public static uint STILL_ACTIVE = 259;
  private const string user32dll = "user32.dll";
  public const short SWP_NOMOVE = 2;
  public const short SWP_NOSIZE = 1;
  public const short SWP_NOZORDER = 4;
  public const int SWP_SHOWWINDOW = 64 /*0x40*/;

  [SuppressUnmanagedCodeSecurity]
  [DllImport("user32.dll")]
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
  [DllImport("user32.dll")]
  [return: MarshalAs(UnmanagedType.Bool)]
  public static extern bool SetForegroundWindow(IntPtr hWnd);

  [SuppressUnmanagedCodeSecurity]
  [DllImport("user32.dll")]
  public static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

  public static uint GetWindowThreadProcessId(IntPtr hWnd)
  {
    return NativeMethods.GetWindowThreadProcessId(hWnd, IntPtr.Zero);
  }

  [SuppressUnmanagedCodeSecurity]
  [DllImport("user32.dll")]
  private static extern uint GetWindowThreadProcessId(IntPtr hWnd, IntPtr ProcessId);

  [SuppressUnmanagedCodeSecurity]
  [DllImport("kernel32.dll")]
  public static extern uint GetCurrentThreadId();

  [DllImport("kernel32.dll")]
  public static extern IntPtr GlobalLock(IntPtr hMem);

  [DllImport("kernel32.dll")]
  public static extern IntPtr GlobalAlloc(uint uFlags, UIntPtr dwBytes);

  [DllImport("kernel32.dll")]
  public static extern bool GlobalUnlock(IntPtr hMem);

  [DllImport("kernel32.dll")]
  public static extern IntPtr GlobalFree(IntPtr hMem);

  [DllImport("kernel32.dll")]
  public static extern int CloseHandle(IntPtr hObject);

  [DllImport("kernel32.dll")]
  public static extern int WaitForSingleObject(IntPtr hHandle, int dwMilliseconds);

  [DllImport("kernel32.dll", SetLastError = true)]
  public static extern bool GetExitCodeProcess(IntPtr hProcess, out uint ExitCode);

  [DllImport("kernel32.dll")]
  public static extern bool CreatePipe(
    out IntPtr phReadPipe,
    out IntPtr phWritePipe,
    IntPtr lpPipeAttributes,
    uint nSize);

  [DllImport("kernel32.dll", SetLastError = true)]
  [return: MarshalAs(UnmanagedType.Bool)]
  public static extern unsafe bool ReadFile(
    IntPtr hfile,
    void* pBuffer,
    int NumberOfBytesToRead,
    int* pNumberOfBytesRead,
    [In] ref NativeOverlapped lpOverlapped);

  [DllImport("kernel32.dll", SetLastError = true)]
  [return: MarshalAs(UnmanagedType.Bool)]
  private static extern bool GetOverlappedResult(
    IntPtr hFile,
    [In] ref NativeOverlapped lpOverlapped,
    out uint lpNumberOfBytesTransferred,
    bool bWait);

  [DllImport("kernel32.dll")]
  public static extern bool CreateProcess(
    string lpApplicationName,
    string lpCommandLine,
    IntPtr lpProcessAttributes,
    IntPtr lpThreadAttributes,
    bool bInheritHandles,
    uint dwCreationFlags,
    IntPtr lpEnvironment,
    string lpCurrentDirectory,
    ref STARTUPINFO lpStartupInfo,
    out PROCESS_INFORMATION lpProcessInformation);

  [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
  public static extern bool TerminateProcess(IntPtr hProcess, uint uExitCode);

  [DllImport("kernel32.dll")]
  public static extern IntPtr GetStdHandle(int StdHandle);

  [DllImport("kernel32.dll")]
  public static extern bool SetStdHandle(int nStdHandle, IntPtr hHandle);

  [DllImport("kernel32.dll")]
  public static extern bool SetHandleInformation(IntPtr hObject, int dwMask, uint dwFlags);

  public static WindowsStyleEnum GetWindowLong(IntPtr hWnd)
  {
    return (WindowsStyleEnum) NativeMethods.GetWindowLong(hWnd, -16);
  }

  public static WindowsStyleExEnum GetWindowLongEx(IntPtr hWnd)
  {
    return (WindowsStyleExEnum) NativeMethods.GetWindowLong(hWnd, -20);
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
  public static extern bool GetWindowRect(IntPtr hWnd, ref RECT lpRect);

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
  public static extern int GetWindowTextW(IntPtr hWnd, [MarshalAs(UnmanagedType.LPWStr)] StringBuilder lpString, int nMaxCount);

  [DllImport("user32.dll")]
  public static extern IntPtr GetDesktopWindow();

  [DllImport("user32.dll")]
  public static extern IntPtr GetDC(IntPtr hWnd);

  [DllImport("user32.dll")]
  public static extern bool ReleaseDC(IntPtr hWnd, IntPtr hDC);

  [DllImport("user32.dll")]
  public static extern int GetSystemMetrics(int mIndex);

  public enum WindowLongFlags
  {
    GWL_USERDATA = -21, // 0xFFFFFFEB
    GWL_EXSTYLE = -20, // 0xFFFFFFEC
    GWL_STYLE = -16, // 0xFFFFFFF0
    GWL_ID = -12, // 0xFFFFFFF4
    GWLP_HWNDPARENT = -8, // 0xFFFFFFF8
    GWLP_HINSTANCE = -6, // 0xFFFFFFFA
    GWL_WNDPROC = -4, // 0xFFFFFFFC
    DWLP_MSGRESULT = 0,
    DWLP_DLGPROC = 4,
    DWLP_USER = 8,
  }

  [Flags]
  public enum WindowStyles : uint
  {
    WS_OVERLAPPED = 0,
    WS_POPUP = 2147483648, // 0x80000000
    WS_CHILD = 1073741824, // 0x40000000
    WS_MINIMIZE = 536870912, // 0x20000000
    WS_VISIBLE = 268435456, // 0x10000000
    WS_DISABLED = 134217728, // 0x08000000
    WS_CLIPSIBLINGS = 67108864, // 0x04000000
    WS_CLIPCHILDREN = 33554432, // 0x02000000
    WS_MAXIMIZE = 16777216, // 0x01000000
    WS_BORDER = 8388608, // 0x00800000
    WS_DLGFRAME = 4194304, // 0x00400000
    WS_VSCROLL = 2097152, // 0x00200000
    WS_HSCROLL = 1048576, // 0x00100000
    WS_SYSMENU = 524288, // 0x00080000
    WS_THICKFRAME = 262144, // 0x00040000
    WS_GROUP = 131072, // 0x00020000
    WS_TABSTOP = 65536, // 0x00010000
    WS_MINIMIZEBOX = WS_GROUP, // 0x00020000
    WS_MAXIMIZEBOX = WS_TABSTOP, // 0x00010000
    WS_CAPTION = WS_DLGFRAME | WS_BORDER, // 0x00C00000
    WS_TILED = 0,
    WS_ICONIC = WS_MINIMIZE, // 0x20000000
    WS_SIZEBOX = WS_THICKFRAME, // 0x00040000
    WS_TILEDWINDOW = WS_SIZEBOX | WS_CAPTION | WS_MAXIMIZEBOX | WS_MINIMIZEBOX | WS_SYSMENU, // 0x00CF0000
    WS_OVERLAPPEDWINDOW = WS_TILEDWINDOW, // 0x00CF0000
    WS_POPUPWINDOW = WS_SYSMENU | WS_BORDER | WS_POPUP, // 0x80880000
    WS_CHILDWINDOW = WS_CHILD, // 0x40000000
    WS_EX_DLGMODALFRAME = 1,
    WS_EX_NOPARENTNOTIFY = 4,
    WS_EX_TOPMOST = 8,
    WS_EX_ACCEPTFILES = 16, // 0x00000010
    WS_EX_TRANSPARENT = 32, // 0x00000020
    WS_EX_MDICHILD = 64, // 0x00000040
    WS_EX_TOOLWINDOW = 128, // 0x00000080
    WS_EX_WINDOWEDGE = 256, // 0x00000100
    WS_EX_CLIENTEDGE = 512, // 0x00000200
    WS_EX_CONTEXTHELP = 1024, // 0x00000400
    WS_EX_RIGHT = 4096, // 0x00001000
    WS_EX_LEFT = 0,
    WS_EX_RTLREADING = 8192, // 0x00002000
    WS_EX_LTRREADING = 0,
    WS_EX_LEFTSCROLLBAR = 16384, // 0x00004000
    WS_EX_RIGHTSCROLLBAR = 0,
    WS_EX_CONTROLPARENT = WS_MAXIMIZEBOX, // 0x00010000
    WS_EX_STATICEDGE = WS_MINIMIZEBOX, // 0x00020000
    WS_EX_APPWINDOW = WS_SIZEBOX, // 0x00040000
    WS_EX_OVERLAPPEDWINDOW = WS_EX_CLIENTEDGE | WS_EX_WINDOWEDGE, // 0x00000300
    WS_EX_PALETTEWINDOW = WS_EX_WINDOWEDGE | WS_EX_TOOLWINDOW | WS_EX_TOPMOST, // 0x00000188
    WS_EX_LAYERED = WS_SYSMENU, // 0x00080000
    WS_EX_NOINHERITLAYOUT = WS_HSCROLL, // 0x00100000
    WS_EX_LAYOUTRTL = WS_DLGFRAME, // 0x00400000
    WS_EX_COMPOSITED = WS_CLIPCHILDREN, // 0x02000000
    WS_EX_NOACTIVATE = WS_DISABLED, // 0x08000000
  }

  public static class HWND
  {
    public static readonly IntPtr NoTopMost = new IntPtr(-2);
    public static readonly IntPtr TopMost = new IntPtr(-1);
    public static readonly IntPtr Top = new IntPtr(0);
    public static readonly IntPtr Bottom = new IntPtr(1);
  }

  [Flags]
  public enum CreateProcessFlags : uint
  {
    DEBUG_PROCESS = 1,
    DEBUG_ONLY_THIS_PROCESS = 2,
    CREATE_SUSPENDED = 4,
    DETACHED_PROCESS = 8,
    CREATE_NEW_CONSOLE = 16, // 0x00000010
    NORMAL_PRIORITY_CLASS = 32, // 0x00000020
    IDLE_PRIORITY_CLASS = 64, // 0x00000040
    HIGH_PRIORITY_CLASS = 128, // 0x00000080
    REALTIME_PRIORITY_CLASS = 256, // 0x00000100
    CREATE_NEW_PROCESS_GROUP = 512, // 0x00000200
    CREATE_UNICODE_ENVIRONMENT = 1024, // 0x00000400
    CREATE_SEPARATE_WOW_VDM = 2048, // 0x00000800
    CREATE_SHARED_WOW_VDM = 4096, // 0x00001000
    CREATE_FORCEDOS = 8192, // 0x00002000
    BELOW_NORMAL_PRIORITY_CLASS = 16384, // 0x00004000
    ABOVE_NORMAL_PRIORITY_CLASS = 32768, // 0x00008000
    INHERIT_PARENT_AFFINITY = 65536, // 0x00010000
    INHERIT_CALLER_PRIORITY = 131072, // 0x00020000
    CREATE_PROTECTED_PROCESS = 262144, // 0x00040000
    EXTENDED_STARTUPINFO_PRESENT = 524288, // 0x00080000
    PROCESS_MODE_BACKGROUND_BEGIN = 1048576, // 0x00100000
    PROCESS_MODE_BACKGROUND_END = 2097152, // 0x00200000
    CREATE_BREAKAWAY_FROM_JOB = 16777216, // 0x01000000
    CREATE_PRESERVE_CODE_AUTHZ_LEVEL = 33554432, // 0x02000000
    CREATE_DEFAULT_ERROR_MODE = 67108864, // 0x04000000
    CREATE_NO_WINDOW = 134217728, // 0x08000000
    PROFILE_USER = 268435456, // 0x10000000
    PROFILE_KERNEL = 536870912, // 0x20000000
    PROFILE_SERVER = 1073741824, // 0x40000000
    CREATE_IGNORE_SYSTEM_DEFAULT = 2147483648, // 0x80000000
  }
}
