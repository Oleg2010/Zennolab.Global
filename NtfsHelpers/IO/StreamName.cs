// Decompiled with JetBrains decompiler
// Type: Global.NtfsHelpers.IO.StreamName
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.NtfsHelpers.IO;

internal sealed class StreamName : IDisposable
{
  private static readonly SafeHGlobalHandle _invalidBlock = SafeHGlobalHandle.Invalid();
  private SafeHGlobalHandle _memoryBlock = StreamName._invalidBlock;

  public SafeHGlobalHandle MemoryBlock => this._memoryBlock;

  public void Dispose()
  {
    if (this._memoryBlock.IsInvalid)
      return;
    this._memoryBlock.Dispose();
    this._memoryBlock = StreamName._invalidBlock;
  }

  public void EnsureCapacity(int capacity)
  {
    int bytes = this._memoryBlock.IsInvalid ? 0 : this._memoryBlock.Size;
    if (capacity <= bytes)
      return;
    if (bytes != 0)
      bytes <<= 1;
    if (capacity > bytes)
      bytes = capacity;
    if (!this._memoryBlock.IsInvalid)
      this._memoryBlock.Dispose();
    this._memoryBlock = SafeHGlobalHandle.Allocate(bytes);
  }

  public string ReadString(int length)
  {
    if (0 >= length || this._memoryBlock.IsInvalid)
      return (string) null;
    if (length > this._memoryBlock.Size)
      length = this._memoryBlock.Size;
    return Marshal.PtrToStringUni(this._memoryBlock.DangerousGetHandle(), length);
  }

  public string ReadStreamName(int length)
  {
    string str = this.ReadString(length);
    if (!string.IsNullOrEmpty(str))
    {
      int num1 = str.IndexOf(':', 1);
      if (-1 != num1)
      {
        str = str.Substring(1, num1 - 1);
      }
      else
      {
        int num2 = str.IndexOf(char.MinValue);
        str = 1 >= num2 ? (string) null : str.Substring(1, num2 - 1);
      }
    }
    return str;
  }
}
