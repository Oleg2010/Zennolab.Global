// Decompiled with JetBrains decompiler
// Type: Global.TcpHelper.TcpRow
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Net;
using System.Net.NetworkInformation;

#nullable disable
namespace Global.TcpHelper;

public class TcpRow
{
  private IPEndPoint _localEndPoint;
  private IPEndPoint _remoteEndPoint;
  private TcpState _state;
  private int _processId;

  public TcpRow(IpHelper.TcpRow tcpRow)
  {
    this._state = tcpRow.state;
    this._processId = tcpRow.owningPid;
    int port1 = ((int) tcpRow.localPort1 << 8) + (int) tcpRow.localPort2 + ((int) tcpRow.localPort3 << 24) + ((int) tcpRow.localPort4 << 16 /*0x10*/);
    this._localEndPoint = new IPEndPoint((long) tcpRow.localAddr, port1);
    int port2 = ((int) tcpRow.remotePort1 << 8) + (int) tcpRow.remotePort2 + ((int) tcpRow.remotePort3 << 24) + ((int) tcpRow.remotePort4 << 16 /*0x10*/);
    this._remoteEndPoint = new IPEndPoint((long) tcpRow.remoteAddr, port2);
  }

  public IPEndPoint LocalEndPoint => this._localEndPoint;

  public IPEndPoint RemoteEndPoint => this._remoteEndPoint;

  public TcpState State
  {
    get => this._state;
    set => this._state = value;
  }

  public int ProcessId => this._processId;
}
