// Decompiled with JetBrains decompiler
// Type: Global.WcfHelpers.HostInfo
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.WcfHelpers;

public class HostInfo
{
  public Type HostType { get; set; }

  public object HostObj { get; set; }

  public Uri[] HostAdresses { get; set; }

  public Type EndPointType { get; set; }

  public string[] EndPointAdresses { get; set; }

  public TimeSpan CloseTimeout { get; set; }

  public TimeSpan ReceiveTimeout { get; set; }

  public TimeSpan SendTimeout { get; set; }

  public int MaxConnections { get; set; }

  public int? OverrideBufferSize { get; set; }

  public HostInfo()
  {
    this.HostObj = (object) null;
    this.CloseTimeout = new TimeSpan();
    this.ReceiveTimeout = new TimeSpan();
    this.SendTimeout = new TimeSpan();
    this.MaxConnections = 200;
    this.OverrideBufferSize = new int?();
  }
}
