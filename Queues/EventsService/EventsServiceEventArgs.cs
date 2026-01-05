// Decompiled with JetBrains decompiler
// Type: Global.Queues.EventsService.EventsServiceEventArgs
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.Queues.EventsService;

public class EventsServiceEventArgs : EventArgs
{
  public volatile bool Handled;

  public EventsServiceEventArgs.MethodUpdate Update { get; set; }

  public EventsServiceEventArgs.MethodUpdateAdvance UpdateAdvance { get; set; }

  public object Value { get; set; }

  public EventArgs Args { get; set; }

  public delegate void MethodUpdate(object obj);

  public delegate void MethodUpdateAdvance(EventArgs args);
}
