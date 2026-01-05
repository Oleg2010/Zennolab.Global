// Decompiled with JetBrains decompiler
// Type: Global.Network.ProxyHelper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using NLog;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text.RegularExpressions;
using ZennoLab.InterfacesLibrary.Enums.Http;

#nullable disable
namespace Global.Network;

public static class ProxyHelper
{
  private const string PROXY_WITH_CREDENTIALS_PATTERN = ".*:.*@.*:\\d+";
  private const string PORT_V6 = "(?<=\\[[^\\]]+\\]:)\\d+";
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();

  public static bool ParseProxyV6String(string proxy, out string ip, out int port)
  {
    ip = string.Empty;
    port = 0;
    IPAddress address;
    if (IPAddress.TryParse(proxy, out address) && address.AddressFamily == AddressFamily.InterNetworkV6)
    {
      ip = address.ToString();
      Match match = new Regex("(?<=\\[[^\\]]+\\]:)\\d+").Match(proxy);
      if (match.Success)
        int.TryParse(match.Value, out port);
    }
    return !string.IsNullOrWhiteSpace(ip);
  }

  public static bool ParseProxyString(
    string proxy,
    out ProxyProtocolV4 proxyType,
    out string ip,
    out int port,
    out string login,
    out string pass,
    out bool needProxyAuth)
  {
    proxyType = ProxyProtocolV4.HTTP;
    ip = login = pass = string.Empty;
    port = 0;
    needProxyAuth = false;
    try
    {
      if (!string.IsNullOrEmpty(proxy))
      {
        if (proxy != "without")
        {
          proxy = proxy.Trim();
          string proxyWithoutProtocol = ProxyHelper.GetProxyWithoutProtocol(proxy, out proxyType);
          if (new Regex(".*:.*@.*:\\d+").Match(proxyWithoutProtocol).Success)
          {
            needProxyAuth = true;
            string credentials;
            string proxyWithoutCredentials;
            ProxyHelper.SplitProxyWithCredentials(proxyWithoutProtocol, out credentials, out proxyWithoutCredentials);
            string[] strArray1 = credentials.Split(':');
            if (strArray1.Length != 2)
            {
              if (strArray1.Length != 0)
                ip = strArray1[0];
              return false;
            }
            login = ProxyHelper.UrlDecodeIfRequired(strArray1[0]);
            pass = ProxyHelper.UrlDecodeIfRequired(strArray1[1]);
            string[] strArray2 = proxyWithoutCredentials.Split(':');
            ip = strArray2[0];
            port = Convert.ToInt32(strArray2[1]);
          }
          else
          {
            string[] strArray = proxyWithoutProtocol.Split(':');
            ip = strArray[0];
            if (strArray.Length != 2)
              return false;
            port = Convert.ToInt32(strArray[1]);
          }
          return port != 0;
        }
      }
    }
    catch (Exception ex)
    {
      ProxyHelper._log.Debug(ex, "Error in ProxyHelper.ParseProxyString");
    }
    return false;
  }

  private static string UrlDecodeIfRequired(string value) => value;

  public static bool ParseProxyString(
    string proxy,
    out string proxyType,
    out string ip,
    out int port,
    out string login,
    out string pass,
    out bool needProxyAuth)
  {
    ProxyProtocolV4 proxyType1;
    int num = ProxyHelper.ParseProxyString(proxy, out proxyType1, out ip, out port, out login, out pass, out needProxyAuth) ? 1 : 0;
    proxyType = proxyType1.ToString().ToLower();
    return num != 0;
  }

  public static bool ParseProxyString(string proxy, out string ip, out int port)
  {
    return ProxyHelper.ParseProxyString(proxy, out ProxyProtocolV4 _, out ip, out port, out string _, out string _, out bool _);
  }

  public static string GetProxyWithoutCredentials(string proxy)
  {
    if (string.IsNullOrEmpty(proxy))
      return string.Empty;
    string proxyWithoutProtocol = ProxyHelper.GetProxyWithoutProtocol(proxy, out ProxyProtocolV4 _);
    if (!new Regex(".*:.*@.*:\\d+").Match(proxyWithoutProtocol).Success)
      return proxyWithoutProtocol;
    string proxyWithoutCredentials;
    ProxyHelper.SplitProxyWithCredentials(proxyWithoutProtocol, out string _, out proxyWithoutCredentials);
    return proxyWithoutCredentials;
  }

  private static string GetProxyWithoutProtocol(string proxy, out ProxyProtocolV4 proxyType)
  {
    proxyType = ProxyProtocolV4.HTTP;
    string proxyWithoutProtocol = proxy;
    if (proxy.ToLower().StartsWith("socks4://"))
    {
      proxyType = ProxyProtocolV4.SOCKS4;
      proxyWithoutProtocol = proxy.Substring(9);
    }
    else if (proxy.ToLower().StartsWith("socks5://"))
    {
      proxyType = ProxyProtocolV4.SOCKS5;
      proxyWithoutProtocol = proxy.Substring(9);
    }
    else if (proxy.ToLower().StartsWith("socks://"))
    {
      proxyType = ProxyProtocolV4.SOCKS4;
      proxyWithoutProtocol = proxy.Substring(8);
    }
    else if (proxy.ToLower().StartsWith("http://"))
    {
      proxyType = ProxyProtocolV4.HTTP;
      proxyWithoutProtocol = proxy.Substring(7);
    }
    return proxyWithoutProtocol;
  }

  private static void SplitProxyWithCredentials(
    string proxyWithoutProtocol,
    out string credentials,
    out string proxyWithoutCredentials)
  {
    credentials = proxyWithoutCredentials = string.Empty;
    int length = proxyWithoutProtocol.LastIndexOf('@');
    if (length < 0)
      return;
    credentials = proxyWithoutProtocol.Substring(0, length);
    proxyWithoutCredentials = proxyWithoutProtocol.Substring(length + 1);
  }
}
