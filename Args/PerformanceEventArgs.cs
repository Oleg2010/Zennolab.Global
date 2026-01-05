// Decompiled with JetBrains decompiler
// Type: Global.Args.PerformanceEventArgs
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.Args;

[Serializable]
public class PerformanceEventArgs : EventArgs
{
  public PerformanceEventArgs(
    long availCommitMemory,
    long availMemory,
    float cpuUsage,
    bool showWarning)
  {
    this.AvailCommitMemory = availCommitMemory;
    this.AvailMemory = availMemory;
    this.CpuUsage = cpuUsage;
    this.ShowWarning = showWarning;
  }

  public long AvailCommitMemory { get; }

  public long AvailMemory { get; }

  public float CpuUsage { get; }

  public bool ShowWarning { get; }
}
