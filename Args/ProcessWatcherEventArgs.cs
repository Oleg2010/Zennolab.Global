// Decompiled with JetBrains decompiler
// Type: Global.Args.ProcessWatcherEventArgs
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.Args;

[Serializable]
public class ProcessWatcherEventArgs : EventArgs
{
  public int ProcessId { get; private set; }

  public int ParentProcessId { get; private set; }

  public string ProcessName { get; private set; }

  public ProcessWatcherEventArgs(int processId, int parentProcessId, string processName)
  {
    this.ProcessId = processId;
    this.ParentProcessId = parentProcessId;
    this.ProcessName = processName;
  }
}
