// Decompiled with JetBrains decompiler
// Type: Global.Queues.EventsService.EventsServiceEventQueue
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Global.Queues.EventsService;

public class EventsServiceEventQueue : EventQueue<EventsServiceEventArgs>
{
  private static readonly Lazy<EventsServiceEventQueue> _instance = new Lazy<EventsServiceEventQueue>((Func<EventsServiceEventQueue>) (() => new EventsServiceEventQueue()));

  protected EventsServiceEventQueue() => this._queue = new List<EventsServiceEventArgs>();

  public static EventsServiceEventQueue Events => EventsServiceEventQueue._instance.Value;

  public override void Enqueue(EventsServiceEventArgs value)
  {
    lock (this._syncObj)
    {
      this._queue.Add(value);
      if (this._queue.Count <= this._maxCount)
        return;
      this._maxCount = this._queue.Count;
      this.MaxCount();
    }
  }
}
