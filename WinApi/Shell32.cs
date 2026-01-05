// Decompiled with JetBrains decompiler
// Type: Global.WinApi.Shell32
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.WinApi;

public class Shell32
{
  private const string dllname = "shell32.dll";

  [DllImport("shell32.dll", EntryPoint = "CommandLineToArgvW", CharSet = CharSet.Unicode, SetLastError = true)]
  public static extern IntPtr CommandLineToArgv(string lpCmdLine, out int pNumArgs);
}
