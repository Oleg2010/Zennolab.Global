// Decompiled with JetBrains decompiler
// Type: Global.WcfHelpers.ChannelInfo
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.WcfHelpers;

public class ChannelInfo
{
  public string EndPointAdress { get; set; }

  public int ConnectTriesCount { get; set; }

  public TimeSpan TimeoutAliveCheck { get; set; }

  public TimeSpan TimeoutProcessStart { get; set; }

  public TimeSpan CloseTimeout { get; set; }

  public TimeSpan ReceiveTimeout { get; set; }

  public TimeSpan SendTimeout { get; set; }

  public TimeSpan OperationTimeout { get; set; }

  public int MaxConnections { get; set; }

  public object CallbackObj { get; set; }

  public ChannelInfo()
  {
    this.ConnectTriesCount = 5;
    this.TimeoutAliveCheck = new TimeSpan(0, 1, 0);
    this.TimeoutProcessStart = new TimeSpan(0, 0, 0, 1);
    this.CloseTimeout = new TimeSpan();
    this.ReceiveTimeout = new TimeSpan();
    this.SendTimeout = new TimeSpan();
    this.OperationTimeout = new TimeSpan();
    this.MaxConnections = 200;
    this.CallbackObj = (object) null;
  }
}
