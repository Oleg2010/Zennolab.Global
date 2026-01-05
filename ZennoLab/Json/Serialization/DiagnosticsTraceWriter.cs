// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Serialization.DiagnosticsTraceWriter
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Diagnostics;

#nullable disable
namespace Global.ZennoLab.Json.Serialization;

public class DiagnosticsTraceWriter : ITraceWriter
{
  public TraceLevel LevelFilter { get; set; }

  private TraceEventType GetTraceEventType(TraceLevel level)
  {
    switch (level)
    {
      case TraceLevel.Error:
        return TraceEventType.Error;
      case TraceLevel.Warning:
        return TraceEventType.Warning;
      case TraceLevel.Info:
        return TraceEventType.Information;
      case TraceLevel.Verbose:
        return TraceEventType.Verbose;
      default:
        throw new ArgumentOutOfRangeException(nameof (level));
    }
  }

  public void Trace(TraceLevel level, string message, Exception ex)
  {
    if (level == TraceLevel.Off)
      return;
    TraceEventCache eventCache = new TraceEventCache();
    TraceEventType traceEventType = this.GetTraceEventType(level);
    foreach (TraceListener listener in System.Diagnostics.Trace.Listeners)
    {
      if (!listener.IsThreadSafe)
      {
        lock (listener)
          listener.TraceEvent(eventCache, "Newtonsoft.Json", traceEventType, 0, message);
      }
      else
        listener.TraceEvent(eventCache, "Newtonsoft.Json", traceEventType, 0, message);
      if (System.Diagnostics.Trace.AutoFlush)
        listener.Flush();
    }
  }
}
