// Decompiled with JetBrains decompiler
// Type: Global.Args.OutOfMemoryEventArgs
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.Args;

[Serializable]
public class OutOfMemoryEventArgs : EventArgs
{
  public OutOfMemoryEventArgs()
  {
  }

  public OutOfMemoryEventArgs(long commitMemory, long memory)
  {
    this.CommitMemory = commitMemory;
    this.Memory = memory;
  }

  public long CommitMemory { get; }

  public long Memory { get; }
}
