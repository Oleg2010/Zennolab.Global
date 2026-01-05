// Decompiled with JetBrains decompiler
// Type: Global.WinApi.LogonSid
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.ComponentModel;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.WinApi;

public class LogonSid
{
  private const int UOI_USER_SID = 4;

  [DllImport("user32.dll")]
  private static extern bool GetUserObjectInformation(
    IntPtr hObj,
    int nIndex,
    [MarshalAs(UnmanagedType.LPArray)] byte[] pvInfo,
    int nLength,
    out uint lpnLengthNeeded);

  [DllImport("user32.dll")]
  private static extern IntPtr GetThreadDesktop(int dwThreadId);

  [DllImport("kernel32.dll")]
  public static extern int GetCurrentThreadId();

  [DllImport("advapi32", CharSet = CharSet.Auto, SetLastError = true)]
  private static extern bool ConvertSidToStringSid([MarshalAs(UnmanagedType.LPArray)] byte[] pSID, out IntPtr ptrSid);

  public static string GetLogonSid()
  {
    string logonSid = "";
    IntPtr threadDesktop = LogonSid.GetThreadDesktop(LogonSid.GetCurrentThreadId());
    byte[] pSID = new byte[100];
    byte[] pvInfo = pSID;
    uint num;
    ref uint local = ref num;
    LogonSid.GetUserObjectInformation(threadDesktop, 4, pvInfo, 100, out local);
    IntPtr ptrSid;
    if (!LogonSid.ConvertSidToStringSid(pSID, out ptrSid))
      throw new Win32Exception();
    try
    {
      logonSid = Marshal.PtrToStringAuto(ptrSid);
    }
    catch
    {
    }
    return logonSid;
  }
}
