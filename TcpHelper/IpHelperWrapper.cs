// Decompiled with JetBrains decompiler
// Type: Global.TcpHelper.IpHelperWrapper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.TcpHelper;

public static class IpHelperWrapper
{
  public static IpHelper.MIB_TCPSTATS GetTcpStats()
  {
    IpHelper.MIB_TCPSTATS pStats = new IpHelper.MIB_TCPSTATS();
    IpHelper.GetTcpStatistics(ref pStats);
    return pStats;
  }

  public static TcpTable GetExtendedTcpTable(bool sorted)
  {
    List<TcpRow> tcpRowList = new List<TcpRow>();
    IntPtr num = IntPtr.Zero;
    int tcpTableLength = 0;
    if (IpHelper.GetExtendedTcpTable(num, ref tcpTableLength, sorted, 2, IpHelper.TcpTableType.OwnerPidAll, 0) != 0U)
    {
      try
      {
        num = Marshal.AllocHGlobal(tcpTableLength);
        if (IpHelper.GetExtendedTcpTable(num, ref tcpTableLength, true, 2, IpHelper.TcpTableType.OwnerPidAll, 0) == 0U)
        {
          IpHelper.TcpTable structure = (IpHelper.TcpTable) Marshal.PtrToStructure(num, typeof (IpHelper.TcpTable));
          IntPtr ptr = (IntPtr) ((long) num + (long) Marshal.SizeOf<uint>(structure.length));
          for (int index = 0; (long) index < (long) structure.length; ++index)
          {
            tcpRowList.Add(new TcpRow((IpHelper.TcpRow) Marshal.PtrToStructure(ptr, typeof (IpHelper.TcpRow))));
            ptr = (IntPtr) ((long) ptr + (long) Marshal.SizeOf(typeof (IpHelper.TcpRow)));
          }
        }
      }
      finally
      {
        if (num != IntPtr.Zero)
          Marshal.FreeHGlobal(num);
      }
    }
    return new TcpTable((IEnumerable<TcpRow>) tcpRowList);
  }

  public static void CloseAllTcpConnections(int processId)
  {
    IntPtr num1 = IntPtr.Zero;
    int tcpTableLength = 0;
    if (IpHelper.GetExtendedTcpTable(num1, ref tcpTableLength, false, 2, IpHelper.TcpTableType.OwnerPidAll, 0) == 0U)
      return;
    try
    {
      num1 = Marshal.AllocHGlobal(tcpTableLength);
      if (IpHelper.GetExtendedTcpTable(num1, ref tcpTableLength, true, 2, IpHelper.TcpTableType.OwnerPidAll, 0) != 0U)
        return;
      IpHelper.TcpTable structure1 = (IpHelper.TcpTable) Marshal.PtrToStructure(num1, typeof (IpHelper.TcpTable));
      IntPtr ptr = (IntPtr) ((long) num1 + (long) Marshal.SizeOf<uint>(structure1.length));
      for (int index = 0; (long) index < (long) structure1.length; ++index)
      {
        IpHelper.TcpRow structure2 = Marshal.PtrToStructure<IpHelper.TcpRow>(ptr);
        if (new TcpRow(structure2).ProcessId == processId)
        {
          structure2.state = TcpState.DeleteTcb;
          IntPtr num2 = Marshal.AllocCoTaskMem(Marshal.SizeOf<IpHelper.TcpRow>(structure2));
          Marshal.StructureToPtr<IpHelper.TcpRow>(structure2, num2, false);
          IpHelper.SetTcpEntry(num2);
        }
        ptr = (IntPtr) ((long) ptr + (long) Marshal.SizeOf(typeof (IpHelper.TcpRow)));
      }
    }
    finally
    {
      if (num1 != IntPtr.Zero)
        Marshal.FreeHGlobal(num1);
    }
  }

  public static List<IPAddress> CloseAllProxyTcpConnections(int processId, string ip, int port)
  {
    IntPtr num1 = IntPtr.Zero;
    int tcpTableLength = 0;
    IPAddress ipAddress = IPAddress.Parse(ip);
    List<IPAddress> ipAddressList = new List<IPAddress>();
    if (IpHelper.GetExtendedTcpTable(num1, ref tcpTableLength, false, 2, IpHelper.TcpTableType.OwnerPidAll, 0) != 0U)
    {
      try
      {
        num1 = Marshal.AllocHGlobal(tcpTableLength);
        if (IpHelper.GetExtendedTcpTable(num1, ref tcpTableLength, true, 2, IpHelper.TcpTableType.OwnerPidAll, 0) == 0U)
        {
          IpHelper.TcpTable structure1 = (IpHelper.TcpTable) Marshal.PtrToStructure(num1, typeof (IpHelper.TcpTable));
          IntPtr ptr = (IntPtr) ((long) num1 + (long) Marshal.SizeOf<uint>(structure1.length));
          for (int index = 0; (long) index < (long) structure1.length; ++index)
          {
            IpHelper.TcpRow structure2 = Marshal.PtrToStructure<IpHelper.TcpRow>(ptr);
            TcpRow tcpRow = new TcpRow(structure2);
            if (tcpRow.ProcessId == processId && tcpRow.RemoteEndPoint.Address.Equals((object) ipAddress) && tcpRow.RemoteEndPoint.Port == port)
            {
              ipAddressList.Add(tcpRow.LocalEndPoint.Address);
              structure2.state = TcpState.DeleteTcb;
              IntPtr num2 = Marshal.AllocCoTaskMem(Marshal.SizeOf<IpHelper.TcpRow>(structure2));
              Marshal.StructureToPtr<IpHelper.TcpRow>(structure2, num2, false);
              IpHelper.SetTcpEntry(num2);
            }
            ptr = (IntPtr) ((long) ptr + (long) Marshal.SizeOf(typeof (IpHelper.TcpRow)));
          }
        }
      }
      finally
      {
        if (num1 != IntPtr.Zero)
          Marshal.FreeHGlobal(num1);
      }
    }
    return ipAddressList;
  }

  public static List<IPAddress> CloseAllProxyTcpConnections(int processId, string ip)
  {
    IntPtr num1 = IntPtr.Zero;
    int tcpTableLength = 0;
    IPAddress ipAddress = IPAddress.Parse(ip);
    List<IPAddress> ipAddressList = new List<IPAddress>();
    if (IpHelper.GetExtendedTcpTable(num1, ref tcpTableLength, false, 2, IpHelper.TcpTableType.OwnerPidAll, 0) != 0U)
    {
      try
      {
        num1 = Marshal.AllocHGlobal(tcpTableLength);
        if (IpHelper.GetExtendedTcpTable(num1, ref tcpTableLength, true, 2, IpHelper.TcpTableType.OwnerPidAll, 0) == 0U)
        {
          IpHelper.TcpTable structure1 = (IpHelper.TcpTable) Marshal.PtrToStructure(num1, typeof (IpHelper.TcpTable));
          IntPtr ptr = (IntPtr) ((long) num1 + (long) Marshal.SizeOf<uint>(structure1.length));
          for (int index = 0; (long) index < (long) structure1.length; ++index)
          {
            IpHelper.TcpRow structure2 = Marshal.PtrToStructure<IpHelper.TcpRow>(ptr);
            TcpRow tcpRow = new TcpRow(structure2);
            if (tcpRow.ProcessId == processId && tcpRow.RemoteEndPoint.Address.Equals((object) ipAddress))
            {
              ipAddressList.Add(tcpRow.LocalEndPoint.Address);
              structure2.state = TcpState.DeleteTcb;
              IntPtr num2 = Marshal.AllocCoTaskMem(Marshal.SizeOf<IpHelper.TcpRow>(structure2));
              Marshal.StructureToPtr<IpHelper.TcpRow>(structure2, num2, false);
              IpHelper.SetTcpEntry(num2);
            }
            ptr = (IntPtr) ((long) ptr + (long) Marshal.SizeOf(typeof (IpHelper.TcpRow)));
          }
        }
      }
      finally
      {
        if (num1 != IntPtr.Zero)
          Marshal.FreeHGlobal(num1);
      }
    }
    return ipAddressList;
  }

  public static void CloseAllTcpConnections(int processId, List<IPAddress> ipList)
  {
    IntPtr num1 = IntPtr.Zero;
    int tcpTableLength = 0;
    if (IpHelper.GetExtendedTcpTable(num1, ref tcpTableLength, false, 2, IpHelper.TcpTableType.OwnerPidAll, 0) == 0U)
      return;
    try
    {
      num1 = Marshal.AllocHGlobal(tcpTableLength);
      if (IpHelper.GetExtendedTcpTable(num1, ref tcpTableLength, true, 2, IpHelper.TcpTableType.OwnerPidAll, 0) != 0U)
        return;
      IpHelper.TcpTable structure1 = (IpHelper.TcpTable) Marshal.PtrToStructure(num1, typeof (IpHelper.TcpTable));
      IntPtr ptr = (IntPtr) ((long) num1 + (long) Marshal.SizeOf<uint>(structure1.length));
      for (int index = 0; (long) index < (long) structure1.length; ++index)
      {
        IpHelper.TcpRow structure2 = Marshal.PtrToStructure<IpHelper.TcpRow>(ptr);
        TcpRow tcpRow = new TcpRow(structure2);
        if (tcpRow.ProcessId == processId && ipList.Contains(tcpRow.RemoteEndPoint.Address))
        {
          structure2.state = TcpState.DeleteTcb;
          IntPtr num2 = Marshal.AllocCoTaskMem(Marshal.SizeOf<IpHelper.TcpRow>(structure2));
          Marshal.StructureToPtr<IpHelper.TcpRow>(structure2, num2, false);
          IpHelper.SetTcpEntry(num2);
        }
        ptr = (IntPtr) ((long) ptr + (long) Marshal.SizeOf(typeof (IpHelper.TcpRow)));
      }
    }
    finally
    {
      if (num1 != IntPtr.Zero)
        Marshal.FreeHGlobal(num1);
    }
  }
}
