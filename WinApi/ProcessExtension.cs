// Decompiled with JetBrains decompiler
// Type: Global.WinApi.ProcessExtension
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Microsoft.Win32.SafeHandles;
using NLog;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

#nullable disable
namespace Global.WinApi;

public class ProcessExtension
{
  public static string kDesktopSdFormat = "O:SYG:SYD:(A;;0xf01ff;;;SY)(A;;0xf01ff;;;%s)";
  public static string kLowIntegrityMandatoryLabel = "S:(ML;CIOI;NW;;;LW)";
  private static Logger _log = LogManager.GetCurrentClassLogger();

  public static unsafe int Read(byte[] buffer, int index, int count, SafeFileHandle hStdOut)
  {
    int num = 0;
    fixed (byte* numPtr = buffer)
    {
      if (!Kernel32.ReadFile(hStdOut, (void*) (numPtr + index), count, &num, (int*) null))
        return 0;
    }
    return num;
  }

  private static void CheckRetCodeAndThrow(bool retCode, string errorMessage)
  {
    if (!retCode)
    {
      int lastWin32Error = Marshal.GetLastWin32Error();
      throw new ProcessExtension.StartProcessException($"{errorMessage} Error code = {lastWin32Error}");
    }
  }

  public static Process CreateAndStartProcess(
    string exePath,
    string commandLine,
    string desktopName,
    ProcessExtension.ProcessDataReceivedEventHandler output,
    ProcessExtension.ProcessDataReceivedEventHandler error,
    STARTF dwFlags,
    ShowWindowCommands wShowWindow,
    CreateProcessFlags dwCreationFlags,
    Func<string, bool> closeThreadConditonal = null,
    IReadOnlyDictionary<string, string> environmentVariables = null)
  {
    SECURITY_ATTRIBUTES structure = new SECURITY_ATTRIBUTES()
    {
      bInheritHandle = true,
      lpSecurityDescriptor = IntPtr.Zero,
      length = (uint) Marshal.SizeOf(typeof (SECURITY_ATTRIBUTES))
    };
    IntPtr lpPipeAttributes = Marshal.AllocHGlobal(Marshal.SizeOf(typeof (STARTUPINFO)));
    IntPtr ptr = lpPipeAttributes;
    Marshal.StructureToPtr<SECURITY_ATTRIBUTES>(structure, ptr, true);
    SafeFileHandle hReadOut = (SafeFileHandle) null;
    SafeFileHandle hWriteOut = (SafeFileHandle) null;
    SafeFileHandle hReadError = (SafeFileHandle) null;
    SafeFileHandle hWriteError = (SafeFileHandle) null;
    if (output != null)
    {
      ProcessExtension.CheckRetCodeAndThrow(Kernel32.CreatePipe(out hReadOut, out hWriteOut, lpPipeAttributes, 0U), "Can't create a pipe for ReadOut");
      ProcessExtension.CheckRetCodeAndThrow(Kernel32.SetHandleInformation(hReadOut, HANDLE_FLAG.HANDLE_FLAG_INHERIT, 0U), "Can't set handle information for ReadOut");
    }
    if (error != null)
    {
      ProcessExtension.CheckRetCodeAndThrow(Kernel32.CreatePipe(out hReadError, out hWriteError, lpPipeAttributes, 0U), "Can't create a pipe for ReadError");
      ProcessExtension.CheckRetCodeAndThrow(Kernel32.SetHandleInformation(hReadError, HANDLE_FLAG.HANDLE_FLAG_INHERIT, 0U), "Can't set handle information for ReadError");
    }
    STARTUPINFO lpStartupInfo = new STARTUPINFO();
    lpStartupInfo.cb = (uint) Marshal.SizeOf<STARTUPINFO>(lpStartupInfo);
    lpStartupInfo.lpDesktop = desktopName;
    lpStartupInfo.dwFlags = dwFlags;
    lpStartupInfo.wShowWindow = wShowWindow;
    lpStartupInfo.hStdOutput = hWriteOut != null ? hWriteOut.DangerousGetHandle() : IntPtr.Zero;
    lpStartupInfo.hStdError = hWriteError != null ? hWriteError.DangerousGetHandle() : IntPtr.Zero;
    GCHandle gcHandle = new GCHandle();
    IntPtr lpEnvironment = IntPtr.Zero;
    if (environmentVariables != null)
    {
      dwCreationFlags |= CreateProcessFlags.CREATE_UNICODE_ENVIRONMENT;
      gcHandle = GCHandle.Alloc((object) Encoding.Unicode.GetBytes(ProcessExtension.GetEnvironmentVariablesBlock(environmentVariables)), GCHandleType.Pinned);
      lpEnvironment = gcHandle.AddrOfPinnedObject();
    }
    PROCESS_INFORMATION lpProcessInformation;
    try
    {
      ProcessExtension.CheckRetCodeAndThrow(Kernel32.CreateProcess(exePath, commandLine, IntPtr.Zero, IntPtr.Zero, true, (uint) dwCreationFlags, lpEnvironment, (string) null, ref lpStartupInfo, out lpProcessInformation), "Can't start the process " + commandLine);
    }
    finally
    {
      if (gcHandle.IsAllocated)
        gcHandle.Free();
    }
    int dwProcessId = (int) lpProcessInformation.dwProcessId;
    Process proc;
    try
    {
      proc = Process.GetProcessById(dwProcessId);
    }
    finally
    {
      Kernel32.CloseHandle(lpProcessInformation.hProcess);
      Kernel32.CloseHandle(lpProcessInformation.hThread);
    }
    bool isNeedToStopThreads = false;
    if (error != null)
      new Thread((ThreadStart) (() => ReadPipe(hReadError, error, proc, closeThreadConditonal)))
      {
        Name = $"chromeProc.Error id={dwProcessId}",
        IsBackground = true
      }.Start();
    if (output != null)
      new Thread((ThreadStart) (() => ReadPipe(hReadOut, output, proc, closeThreadConditonal)))
      {
        Name = $"chromeProc.Output id={dwProcessId}",
        IsBackground = true
      }.Start();
    new Thread((ThreadStart) (() =>
    {
      while (true)
      {
        int num = isNeedToStopThreads ? 1 : 0;
        bool flag;
        try
        {
          flag = proc.HasExited;
        }
        catch (InvalidOperationException ex)
        {
          flag = true;
        }
        if (!(flag | isNeedToStopThreads))
          Thread.Sleep(1);
        else
          break;
      }
      ProcessExtension.ProcessDataReceivedEventHandler receivedEventHandler1 = output;
      if (receivedEventHandler1 != null)
        receivedEventHandler1((object) proc, (string) null);
      ProcessExtension.ProcessDataReceivedEventHandler receivedEventHandler2 = error;
      if (receivedEventHandler2 != null)
        receivedEventHandler2((object) proc, (string) null);
      hWriteOut?.Close();
      hWriteError?.Close();
    }))
    {
      Name = "chromeProc.Status",
      IsBackground = true
    }.Start();
    return proc;

    void ReadPipe(
      SafeFileHandle readOut,
      ProcessExtension.ProcessDataReceivedEventHandler handler,
      Process process,
      Func<string, bool> conditonal)
    {
      byte[] numArray = new byte[2048 /*0x0800*/];
      while (true)
      {
        int count = ProcessExtension.Read(numArray, 0, numArray.Length, readOut);
        if (count > 0)
        {
          string str1 = Encoding.ASCII.GetString(numArray, 0, count);
          if (!string.IsNullOrEmpty(str1))
          {
            string str2 = str1;
            string[] separator = new string[3]
            {
              "\r\n",
              "\r",
              "\n"
            };
            foreach (string line in str2.Split(separator, StringSplitOptions.None))
            {
              try
              {
                if (handler != null)
                  handler((object) process, line);
              }
              catch (Exception ex)
              {
                ProcessExtension._log.Debug(ex, "failed during handler invokation in CreateAndStartProcess.ReadPipe");
              }
              if (conditonal != null && conditonal(line))
              {
                isNeedToStopThreads = true;
                return;
              }
            }
          }
          Thread.Sleep(1);
        }
        else
          break;
      }
    }
  }

  private static string GetEnvironmentVariablesBlock(IReadOnlyDictionary<string, string> sd)
  {
    string[] array = sd.Keys.ToArray<string>();
    Array.Sort<string>(array, (IComparer<string>) StringComparer.OrdinalIgnoreCase);
    StringBuilder stringBuilder = new StringBuilder();
    for (int index = 0; index < sd.Count; ++index)
    {
      stringBuilder.Append(array[index]);
      stringBuilder.Append('=');
      stringBuilder.Append(sd[array[index]]);
      stringBuilder.Append(char.MinValue);
    }
    stringBuilder.Append(char.MinValue);
    return stringBuilder.ToString();
  }

  public class StartProcessException(string message) : Exception(message)
  {
  }

  public delegate void ProcessDataReceivedEventHandler(object sender, string line);

  internal sealed class Pipe : IDisposable
  {
    private FileStream readStream;
    private FileStream writeStream;

    public FileStream ReadStream => this.readStream;

    public FileStream WriteStream => this.writeStream;

    public Pipe(SECURITY_ATTRIBUTES securityAttributes)
    {
      SafeFileHandle hReadPipe;
      SafeFileHandle hWritePipe;
      ProcessExtension.CheckRetCodeAndThrow(Kernel32.CreatePipe(out hReadPipe, out hWritePipe, ref securityAttributes, 0), "Can't create a pipe");
      this.readStream = new FileStream(hReadPipe, FileAccess.Read);
      this.writeStream = new FileStream(hWritePipe, FileAccess.Write);
    }

    public void Dispose()
    {
      if (this.readStream != null)
        this.readStream.Dispose();
      if (this.writeStream == null)
        return;
      this.writeStream.Dispose();
    }
  }
}
