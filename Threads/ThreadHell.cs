// Decompiled with JetBrains decompiler
// Type: Global.Threads.ThreadHell
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.Properties;
using NLog;
using System;
using System.Collections.Concurrent;
using System.Threading;

#nullable disable
namespace Global.Threads;

public class ThreadHell
{
  private readonly ConcurrentDictionary<int, Thread> _usedThreads = new ConcurrentDictionary<int, Thread>();
  private readonly ConcurrentDictionary<int, Thread> _freeThreads = new ConcurrentDictionary<int, Thread>();
  private readonly ConcurrentQueue<Tuple<ThreadHell.Worker, object>> _workers = new ConcurrentQueue<Tuple<ThreadHell.Worker, object>>();
  private volatile int _maxCount;
  private readonly Random _rnd;
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();

  public ThreadHell()
  {
    this._rnd = new Random((int) DateTime.Now.Ticks);
    this._maxCount = 200;
  }

  private void ThreadHellThreadStarted(int index)
  {
    if (!this._freeThreads.ContainsKey(index))
      return;
    Thread freeThread = this._freeThreads[index];
    if (!this._usedThreads.ContainsKey(index) && !this._usedThreads.TryAdd(index, freeThread))
      ThreadHell._log.Debug(ZennoLab_GlobalStringResources.ошибка_загрузки_потока_threadhell);
    if (this._freeThreads.TryRemove(index, out Thread _))
      return;
    ThreadHell._log.Debug(ZennoLab_GlobalStringResources.ошибка_загрузки_потока_threadhell4335938a_d09a_4661_b942_b520f9f5a7fa);
  }

  private void ThreadHellThreadFinished(int index)
  {
    if (!this._usedThreads.ContainsKey(index))
      return;
    Thread usedThread = this._usedThreads[index];
    if (!this._freeThreads.ContainsKey(index) && !this._freeThreads.TryAdd(index, usedThread))
      ThreadHell._log.Debug(ZennoLab_GlobalStringResources.ошибка_освобождения_потока_thread);
    if (this._usedThreads.TryRemove(index, out Thread _))
      return;
    ThreadHell._log.Debug(ZennoLab_GlobalStringResources.ошибка_освобождения_потока_thread08408d70_c65f_4a68_a1e1_b8e00c3a533c);
  }

  private void WorkerBody(object o)
  {
    int index = (int) o;
    while (true)
    {
      Tuple<ThreadHell.Worker, object> result;
      if (this._workers.TryDequeue(out result))
      {
        this.ThreadHellThreadStarted(index);
        result.Item1(result.Item2);
        this.ThreadHellThreadFinished(index);
      }
      Thread.Sleep(10);
    }
  }

  public int MaxCount
  {
    get => this._maxCount;
    set => this._maxCount = Math.Min(value, 970);
  }

  public void EnqueueWorker(ThreadHell.Worker worker, object data)
  {
    this._workers.Enqueue(new Tuple<ThreadHell.Worker, object>(worker, data));
    if (this._freeThreads.Count != 0)
      return;
    Thread.Sleep(this._rnd.Next(0, 300));
    if (this._usedThreads.Count + this._freeThreads.Count >= this._maxCount)
      return;
    Thread thread = new Thread(new ParameterizedThreadStart(this.WorkerBody));
    thread.IsBackground = true;
    if (!this._freeThreads.TryAdd(thread.ManagedThreadId, thread))
      ThreadHell._log.Debug(ZennoLab_GlobalStringResources.ошибка_добавления_потока_threadhe);
    else
      thread.Start((object) thread.ManagedThreadId);
  }

  public delegate void Worker(object data);
}
