// Decompiled with JetBrains decompiler
// Type: Global.TimeSync.NtpClient
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

#nullable disable
namespace Global.TimeSync;

public class NtpClient
{
  public static async Task<DateTime> GetNtpTime(string server)
  {
    byte[] myNtpDataArray = new byte[48 /*0x30*/];
    myNtpDataArray[0] = (byte) 27;
    IPEndPoint myIpEndPoint = new IPEndPoint(Dns.GetHostEntry(server).AddressList[0], 123);
    using (Socket mySocket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp))
    {
      await Task.Run((Action) (() =>
      {
        mySocket.Connect((EndPoint) myIpEndPoint);
        mySocket.ReceiveTimeout = 3000;
        mySocket.Send(myNtpDataArray);
        mySocket.Receive(myNtpDataArray);
      }));
      mySocket.Close();
    }
    return NtpClient.ParseNetworkTime(myNtpDataArray);
  }

  private static DateTime ParseNetworkTime(byte[] theByteArray)
  {
    long uint32_1 = (long) BitConverter.ToUInt32(theByteArray, 40);
    ulong uint32_2 = (ulong) BitConverter.ToUInt32(theByteArray, 44);
    return new DateTime(1900, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddMilliseconds((double) (long) ((ulong) ((long) NtpClient.SwapEndianness((ulong) uint32_1) * 1000L) + (ulong) NtpClient.SwapEndianness(uint32_2) * 1000UL / 4294967296UL /*0x0100000000*/));
  }

  private static uint SwapEndianness(ulong x)
  {
    return (uint) ((ulong) ((((long) x & (long) byte.MaxValue) << 24) + (((long) x & 65280L) << 8)) + ((x & 16711680UL /*0xFF0000*/) >> 8) + ((x & 4278190080UL /*0xFF000000*/) >> 24));
  }
}
