// Decompiled with JetBrains decompiler
// Type: Global.Threads.Locker
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using ZennoLab.InterfacesLibrary;

#nullable disable
namespace Global.Threads;

public class Locker : ILocker, IDisposable
{
  private LockMgr _mgr;

  public Locker(LockMgr mgr) => this._mgr = mgr;

  public void Dispose()
  {
    this._mgr?.Release(this);
    this._mgr = (LockMgr) null;
  }
}
