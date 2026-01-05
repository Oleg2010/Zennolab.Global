// Decompiled with JetBrains decompiler
// Type: Global.WinApi.MonitorInfoEx
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Runtime.InteropServices;

#nullable disable
namespace Global.WinApi;

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
internal struct MonitorInfoEx
{
  private const int CCHDEVICENAME = 32 /*0x20*/;
  public int Size;
  public RECT Monitor;
  public RECT WorkArea;
  public uint Flags;
  [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32 /*0x20*/)]
  public string DeviceName;

  public void Init()
  {
    this.Size = 104;
    this.DeviceName = string.Empty;
  }
}
