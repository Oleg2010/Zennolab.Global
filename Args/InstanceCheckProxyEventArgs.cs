// Decompiled with JetBrains decompiler
// Type: Global.Args.InstanceCheckProxyEventArgs
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.Args;

public class InstanceCheckProxyEventArgs : EventArgs
{
  public string Ip { get; private set; }

  public int Port { get; private set; }

  public string Type { get; private set; }

  public string Login { get; private set; }

  public string Password { get; private set; }

  public string RealIp { get; set; }

  public string RealIpV6 { get; set; }

  public bool Success { get; set; }

  public InstanceCheckProxyEventArgs(
    string ip,
    int port,
    string type,
    string login,
    string password)
  {
    this.Ip = ip;
    this.Port = port;
    this.Type = type;
    this.Login = login;
    this.Password = password;
  }
}
