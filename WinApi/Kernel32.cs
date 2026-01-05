// Decompiled with JetBrains decompiler
// Type: Global.WinApi.Kernel32
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Threading;

#nullable disable
namespace Global.WinApi;

public class Kernel32
{
  private const string dllname = "kernel32.dll";

  [DllImport("kernel32.dll", SetLastError = true)]
  private static extern IntPtr CreateToolhelp32Snapshot(SnapshotFlags dwFlags, uint th32ProcessID);

  [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
  private static extern bool Process32First([In] IntPtr hSnapshot, ref PROCESSENTRY32 lppe);

  [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
  private static extern bool Process32Next([In] IntPtr hSnapshot, ref PROCESSENTRY32 lppe);

  [DllImport("kernel32.dll", SetLastError = true)]
  [return: MarshalAs(UnmanagedType.Bool)]
  public static extern bool CloseHandle([In] IntPtr hObject);

  [DllImport("kernel32.dll", SetLastError = true)]
  public static extern uint GetProcessIdOfThread(IntPtr handle);

  public static int GetParentProcessId(int childProcessId)
  {
    IntPtr num = IntPtr.Zero;
    try
    {
      num = Kernel32.CreateToolhelp32Snapshot(SnapshotFlags.Process, 0U);
      PROCESSENTRY32 lppe = new PROCESSENTRY32();
      lppe.dwSize = (uint) Marshal.SizeOf(typeof (PROCESSENTRY32));
      if (Kernel32.Process32First(num, ref lppe))
      {
        while ((long) childProcessId != (long) lppe.th32ProcessID)
        {
          if (!Kernel32.Process32Next(num, ref lppe))
            goto label_7;
        }
        return (int) lppe.th32ParentProcessID;
      }
    }
    catch (Exception ex)
    {
    }
    finally
    {
      Kernel32.CloseHandle(num);
    }
label_7:
    return 0;
  }

  public static List<Process> GetSubprocList(int parentProcessId)
  {
    List<Process> subprocList = new List<Process>();
    foreach (Process process in ((IEnumerable<Process>) Process.GetProcesses()).Where<Process>((Func<Process, bool>) (o => o.Id != parentProcessId)))
    {
      if (Kernel32.GetParentProcessId(process.Id) == parentProcessId)
        subprocList.Add(process);
    }
    return subprocList;
  }

  [DllImport("kernel32.dll", SetLastError = true)]
  public static extern IntPtr GlobalLock(IntPtr hMem);

  [DllImport("kernel32.dll", SetLastError = true)]
  public static extern IntPtr GlobalAlloc(uint uFlags, UIntPtr dwBytes);

  [DllImport("kernel32.dll", SetLastError = true)]
  public static extern bool GlobalUnlock(IntPtr hMem);

  [DllImport("kernel32.dll", SetLastError = true)]
  public static extern IntPtr GlobalFree(IntPtr hMem);

  [DllImport("kernel32.dll", SetLastError = true)]
  public static extern int WaitForSingleObject(IntPtr hHandle, int dwMilliseconds);

  [DllImport("kernel32.dll", SetLastError = true)]
  public static extern bool GetExitCodeProcess(IntPtr hProcess, out uint ExitCode);

  [DllImport("kernel32.dll", SetLastError = true)]
  public static extern bool CreatePipe(
    out SafeFileHandle phReadPipe,
    out SafeFileHandle phWritePipe,
    IntPtr lpPipeAttributes,
    uint nSize);

  [DllImport("kernel32.dll", SetLastError = true)]
  [return: MarshalAs(UnmanagedType.Bool)]
  public static extern bool CreatePipe(
    out SafeFileHandle hReadPipe,
    out SafeFileHandle hWritePipe,
    [In] ref SECURITY_ATTRIBUTES lpPipeAttributes,
    int nSize);

  [DllImport("kernel32.dll", SetLastError = true)]
  [return: MarshalAs(UnmanagedType.Bool)]
  public static extern unsafe bool ReadFile(
    SafeFileHandle hfile,
    void* pBuffer,
    int NumberOfBytesToRead,
    int* pNumberOfBytesRead,
    [In] ref NativeOverlapped lpOverlapped);

  [DllImport("kernel32.dll", SetLastError = true)]
  [return: MarshalAs(UnmanagedType.Bool)]
  public static extern unsafe bool ReadFile(
    SafeFileHandle hfile,
    void* pBuffer,
    int NumberOfBytesToRead,
    int* pNumberOfBytesRead,
    [In] NativeOverlapped* lpOverlapped);

  [DllImport("kernel32.dll", SetLastError = true)]
  [return: MarshalAs(UnmanagedType.Bool)]
  public static extern unsafe bool ReadFile(
    SafeFileHandle hfile,
    void* pBuffer,
    int NumberOfBytesToRead,
    int* pNumberOfBytesRead,
    int* lpOverlapped);

  [DllImport("kernel32.dll", SetLastError = true)]
  [return: MarshalAs(UnmanagedType.Bool)]
  private static extern bool GetOverlappedResult(
    IntPtr hFile,
    [In] ref NativeOverlapped lpOverlapped,
    out uint lpNumberOfBytesTransferred,
    bool bWait);

  [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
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

  [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
  public static extern bool TerminateProcess(IntPtr hProcess, uint uExitCode);

  [DllImport("kernel32.dll", SetLastError = true)]
  public static extern IntPtr GetStdHandle(int StdHandle);

  [DllImport("kernel32.dll", SetLastError = true)]
  public static extern bool SetStdHandle(int nStdHandle, IntPtr hHandle);

  [DllImport("kernel32.dll", SetLastError = true)]
  public static extern bool SetHandleInformation(
    SafeFileHandle hObject,
    HANDLE_FLAG dwMask,
    uint dwFlags);

  [SuppressUnmanagedCodeSecurity]
  [DllImport("kernel32.dll", SetLastError = true)]
  public static extern uint GetCurrentThreadId();

  [DllImport("kernel32.dll", SetLastError = true)]
  public static extern uint GetLastError();
}
