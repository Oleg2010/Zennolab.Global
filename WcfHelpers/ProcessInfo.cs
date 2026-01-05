// Decompiled with JetBrains decompiler
// Type: Global.WcfHelpers.ProcessInfo
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Diagnostics;

#nullable disable
namespace Global.WcfHelpers;

public class ProcessInfo
{
  public ProcessStartInfo ProcessStartInfo { get; set; }

  public int StartProcessCount { get; set; }

  public int RestartProcessCount { get; set; }

  public ProcessPriorityClass? Priority { get; set; }

  public string Name { get; set; }

  public int Pid { get; set; }

  public bool SearchByName { get; set; }

  public bool RestartProcess { get; set; }

  public ProcessInfo()
  {
    this.RestartProcess = true;
    this.Priority = new ProcessPriorityClass?();
  }
}
