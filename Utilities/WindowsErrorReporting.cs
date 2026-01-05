// Decompiled with JetBrains decompiler
// Type: Global.Utilities.WindowsErrorReporting
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.Utilities;

public static class WindowsErrorReporting
{
  public static void SuppressErrorDialogs()
  {
    WindowsErrorReporting.ErrorModes mode = WindowsErrorReporting.ErrorModes.SEM_FAILCRITICALERRORS | WindowsErrorReporting.ErrorModes.SEM_NOGPFAULTERRORBOX | WindowsErrorReporting.ErrorModes.SEM_NOOPENFILEERRORBOX;
    int num = (int) WindowsErrorReporting.SetErrorMode(WindowsErrorReporting.SetErrorMode(mode) | mode);
  }

  public static void AddExcludedApplication(string exeName, bool throwOnError = true)
  {
    int errorCode;
    try
    {
      errorCode = WindowsErrorReporting.WerAddExcludedApplication(exeName, false);
    }
    catch (Exception ex) when (!throwOnError)
    {
      errorCode = 0;
    }
    if (errorCode != 0 & throwOnError)
      throw new ExternalException("WerAddExcludedApplication failed.", errorCode);
  }

  [DllImport("wer.dll", CharSet = CharSet.Unicode, SetLastError = true)]
  private static extern int WerAddExcludedApplication(string pwzExeName, bool bAllUsers);

  [DllImport("kernel32.dll")]
  private static extern WindowsErrorReporting.ErrorModes SetErrorMode(
    WindowsErrorReporting.ErrorModes mode);

  [Flags]
  private enum ErrorModes : uint
  {
    SYSTEM_DEFAULT = 0,
    SEM_FAILCRITICALERRORS = 1,
    SEM_NOALIGNMENTFAULTEXCEPT = 4,
    SEM_NOGPFAULTERRORBOX = 2,
    SEM_NOOPENFILEERRORBOX = 32768, // 0x00008000
  }
}
