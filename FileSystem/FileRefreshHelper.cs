// Decompiled with JetBrains decompiler
// Type: Global.FileSystem.FileRefreshHelper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.SymbolicLinks;
using System;
using System.IO;
using System.Threading;

#nullable disable
namespace Global.FileSystem;

public class FileRefreshHelper
{
  public const long REFRESH_TIMEOUT = 10000000;
  private DateTime _refreshTime;
  private int _sync;

  public FileInfo FileInfo { get; private set; }

  public bool IsFileExists { get; private set; }

  public FileRefreshHelper(string fileName)
  {
    this._sync = 0;
    this._refreshTime = DateTime.MinValue;
    this.FileInfo = new FileInfo(fileName);
    this.IsFileExists = this.FileInfo.Exists;
  }

  public void Refresh()
  {
    if (this._refreshTime.Ticks + 10000000L >= DateTime.Now.Ticks)
      return;
    if (Interlocked.CompareExchange(ref this._sync, 1, 0) == 0)
    {
      try
      {
        string symTarget;
        if (JunctionPoint.TryGetSymbolicTarget(this.FileInfo, out symTarget) && !string.IsNullOrEmpty(symTarget))
          this.FileInfo = new FileInfo(symTarget);
        this.FileInfo.Refresh();
        this.IsFileExists = this.FileInfo.Exists;
      }
      finally
      {
        this._refreshTime = DateTime.Now;
        this._sync = 0;
      }
    }
    else
    {
      while (Interlocked.CompareExchange(ref this._sync, 0, 0) != 0)
        Thread.Sleep(20);
    }
  }
}
