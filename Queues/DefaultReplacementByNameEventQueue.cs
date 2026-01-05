// Decompiled with JetBrains decompiler
// Type: Global.Queues.DefaultReplacementByNameEventQueue
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

#nullable disable
namespace Global.Queues;

public class DefaultReplacementByNameEventQueue
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  private int _timeout;
  private readonly string _name;
  protected Dictionary<string, Action<string>> _queue;
  protected object _syncObj = new object();

  public DefaultReplacementByNameEventQueue(string name, int timeout = 30)
  {
    this._queue = new Dictionary<string, Action<string>>();
    this._name = name;
    this._timeout = timeout;
    this.StartEventThread();
  }

  public int Timeout
  {
    get => this._timeout;
    set => this._timeout = value;
  }

  protected void StartEventThread()
  {
    new Thread((ParameterizedThreadStart) (o =>
    {
      while (true)
      {
        for ((string, Action<string>) valueTuple = this.Dequeue(); valueTuple.Item2 != null; valueTuple = this.Dequeue())
        {
          Action<string> action = valueTuple.Item2;
          try
          {
            action(valueTuple.Item1);
          }
          catch (Exception ex)
          {
            DefaultReplacementByNameEventQueue._log.Debug(ex, "Error in {0} DefaultReplacementByNameEventQueue.EventThread", new object[1]
            {
              (object) this._name
            });
          }
        }
        Thread.Sleep(this._timeout);
      }
    }))
    {
      Name = this._name,
      IsBackground = true
    }.Start();
  }

  public virtual void Enqueue(string name, Action<string> value)
  {
    lock (this._syncObj)
    {
      this._queue.Remove(name);
      this._queue.Add(name, value);
    }
  }

  public virtual (string, Action<string>) Dequeue()
  {
    lock (this._syncObj)
    {
      if (!this._queue.Any<KeyValuePair<string, Action<string>>>())
        return ((string) null, (Action<string>) null);
      KeyValuePair<string, Action<string>> keyValuePair = this._queue.First<KeyValuePair<string, Action<string>>>();
      this._queue.Remove(keyValuePair.Key);
      return (keyValuePair.Key, keyValuePair.Value);
    }
  }
}
