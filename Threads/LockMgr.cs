// Decompiled with JetBrains decompiler
// Type: Global.Threads.LockMgr
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Threading;
using System.Threading.Tasks;
using ZennoLab.InterfacesLibrary;

#nullable disable
namespace Global.Threads;

public class LockMgr : ILockMgr
{
  internal int HighCount;
  internal int LowCount;
  internal Thread CurThread;
  internal int RecursionCount;
  internal readonly SemaphoreSlim Low = new SemaphoreSlim(1, 1);
  internal readonly SemaphoreSlim High = new SemaphoreSlim(1, 1);

  public ILocker HighLock()
  {
    this.Wait(true);
    return (ILocker) new HighLocker(this);
  }

  public ILocker Lock(bool isHigh = false)
  {
    this.Wait(isHigh);
    return !isHigh ? (ILocker) new Locker(this) : (ILocker) new HighLocker(this);
  }

  public async Task<ILocker> HighLockAsync(CancellationToken token = default (CancellationToken))
  {
    LockMgr mgr = this;
    await mgr.WaitAsync(token, true);
    return (ILocker) new HighLocker(mgr);
  }

  public async Task<ILocker> LockAsync(CancellationToken token = default (CancellationToken), bool isHigh = false)
  {
    LockMgr mgr = this;
    await mgr.WaitAsync(token, isHigh);
    return isHigh ? (ILocker) new HighLocker(mgr) : (ILocker) new Locker(mgr);
  }

  private void Wait(bool high = false)
  {
    if (this.CurThread == Thread.CurrentThread)
    {
      Interlocked.Increment(ref this.RecursionCount);
    }
    else
    {
      SpinWait spinWait = new SpinWait();
      if (high)
      {
        Interlocked.Increment(ref this.HighCount);
        this.High.Wait();
        while (Volatile.Read(ref this.LowCount) != 0)
          spinWait.SpinOnce();
      }
      else
      {
        this.Low.Wait();
        while (Volatile.Read(ref this.HighCount) != 0)
          spinWait.SpinOnce();
        try
        {
          this.High.Wait();
          Interlocked.Increment(ref this.LowCount);
        }
        finally
        {
          this.High.Release();
        }
      }
      this.CurThread = Thread.CurrentThread;
    }
  }

  private async Task WaitAsync(CancellationToken token, bool high = false)
  {
    SpinWait spin = new SpinWait();
    if (high)
    {
      Interlocked.Increment(ref this.HighCount);
      await this.High.WaitAsync(token);
      while (Volatile.Read(ref this.LowCount) != 0)
        spin.SpinOnce();
    }
    else
    {
      await this.Low.WaitAsync(token);
      while (Volatile.Read(ref this.HighCount) != 0)
        spin.SpinOnce();
      try
      {
        await this.High.WaitAsync(token);
        Interlocked.Increment(ref this.LowCount);
      }
      finally
      {
        this.High.Release();
      }
    }
  }

  internal void Release(Locker locker)
  {
    if (this.RecursionCount > 0)
    {
      Interlocked.Decrement(ref this.RecursionCount);
    }
    else
    {
      this.RecursionCount = 0;
      this.CurThread = (Thread) null;
      if (locker is HighLocker)
      {
        this.High.Release();
        Interlocked.Decrement(ref this.HighCount);
      }
      else
      {
        this.Low.Release();
        Interlocked.Decrement(ref this.LowCount);
      }
    }
  }
}
