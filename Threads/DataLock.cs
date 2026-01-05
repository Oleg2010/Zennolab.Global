// Decompiled with JetBrains decompiler
// Type: Global.Threads.DataLock
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.Utilities;
using NLog;
using System.Diagnostics;
using System.Threading;

#nullable disable
namespace Global.Threads;

public class DataLock
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  private const int TIMEOUT = 300000;
  private readonly ReaderWriterLockSlim _session = new ReaderWriterLockSlim();
  private readonly bool _isDeveloperMode;
  private string _prevStackTrace;
  private string _curStackTrace;

  public DataLock() => this._isDeveloperMode = this.GetUseDetailedLogFromNlogConfig();

  public void EnterWriteLock()
  {
    this.SaveStack();
    this._session.EnterWriteLock();
  }

  public bool TryEnterWriteLock()
  {
    this.SaveStack();
    bool result = this._session.TryEnterWriteLock(300000);
    this.CheckStack(result);
    return result;
  }

  public void ExitWriteLock()
  {
    if (!this._session.IsWriteLockHeld)
      return;
    this._session.ExitWriteLock();
  }

  public void EnterReadLock() => this._session.EnterReadLock();

  public bool TryEnterReadLock()
  {
    bool result = this._session.TryEnterReadLock(300000);
    this.CheckStack(result);
    return result;
  }

  public bool TryEnterReadLock(int timeout)
  {
    bool result = this._session.TryEnterReadLock(timeout);
    this.CheckStack(result);
    return result;
  }

  public void ExitReadLock()
  {
    if (!this._session.IsReadLockHeld)
      return;
    this._session.ExitReadLock();
  }

  private void SaveStack()
  {
    if (!this._isDeveloperMode)
      return;
    this._curStackTrace = new StackTrace().ToString();
  }

  private void CheckStack(bool result)
  {
    if (!this._isDeveloperMode)
      return;
    if (!result)
      DataLock._log.Debug("Error in DataLock.TryEnterReadLock. StackTrace: " + this._prevStackTrace);
    this._prevStackTrace = this._curStackTrace;
  }

  private bool GetUseDetailedLogFromNlogConfig() => LogHelper.ReadAndUpdateNLogConfig();
}
