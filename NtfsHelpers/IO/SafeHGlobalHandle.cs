// Decompiled with JetBrains decompiler
// Type: Global.NtfsHelpers.IO.SafeHGlobalHandle
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.NtfsHelpers.IO;

internal sealed class SafeHGlobalHandle : SafeHandle
{
  private readonly int _size;

  [ReliabilityContract(Consistency.WillNotCorruptState, Cer.Success)]
  private SafeHGlobalHandle(IntPtr toManage, int size)
    : base(IntPtr.Zero, true)
  {
    this._size = size;
    this.SetHandle(toManage);
  }

  private SafeHGlobalHandle()
    : base(IntPtr.Zero, true)
  {
  }

  public override bool IsInvalid => IntPtr.Zero == this.handle;

  public int Size => this._size;

  public static SafeHGlobalHandle Allocate(int bytes)
  {
    return new SafeHGlobalHandle(Marshal.AllocHGlobal(bytes), bytes);
  }

  public static SafeHGlobalHandle Invalid() => new SafeHGlobalHandle();

  protected override bool ReleaseHandle()
  {
    Marshal.FreeHGlobal(this.handle);
    return true;
  }
}
