// Decompiled with JetBrains decompiler
// Type: Global.TcpHelper.IpHelper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using NLog;
using System;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.TcpHelper;

public static class IpHelper
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  public const int AF_INET = 2;

  [DllImport("iphlpapi.dll", SetLastError = true)]
  public static extern int GetTcpStatistics(ref IpHelper.MIB_TCPSTATS pStats);

  [DllImport("iphlpapi.dll")]
  public static extern int SetTcpEntry(IntPtr pTcprow);

  [DllImport("iphlpapi.dll", SetLastError = true)]
  public static extern uint GetExtendedTcpTable(
    IntPtr tcpTable,
    ref int tcpTableLength,
    bool sort,
    int ipVersion,
    IpHelper.TcpTableType tcpTableType,
    int reserved);

  public enum TcpTableType
  {
    BasicListener,
    BasicConnections,
    BasicAll,
    OwnerPidListener,
    OwnerPidConnections,
    OwnerPidAll,
    OwnerModuleListener,
    OwnerModuleConnections,
    OwnerModuleAll,
  }

  public struct MIB_TCPSTATS
  {
    public int dwRtoAlgorithm;
    public int dwRtoMin;
    public int dwRtoMax;
    public int dwMaxConn;
    public int dwActiveOpens;
    public int dwPassiveOpens;
    public int dwAttemptFails;
    public int dwEstabResets;
    public int dwCurrEstab;
    public int dwInSegs;
    public int dwOutSegs;
    public int dwRetransSegs;
    public int dwInErrs;
    public int dwOutRsts;
    public int dwNumConns;
  }

  public struct TcpTable
  {
    public uint length;
    public IpHelper.TcpRow row;
  }

  public struct TcpRow
  {
    public TcpState state;
    public uint localAddr;
    public byte localPort1;
    public byte localPort2;
    public byte localPort3;
    public byte localPort4;
    public uint remoteAddr;
    public byte remotePort1;
    public byte remotePort2;
    public byte remotePort3;
    public byte remotePort4;
    public int owningPid;
  }

  public struct TcpRow2(
    int state,
    uint localEndAddr,
    int localEndPort,
    uint remoteEndAddr,
    int remoteEndPort,
    int pid)
  {
    public int State = state;
    public uint LocalEndAddr = localEndAddr;
    public int LocalEndPort = localEndPort;
    public uint RemoteEndAddr = remoteEndAddr;
    public int RemoteEndPort = remoteEndPort;
    public int Pid = pid;
  }
}
