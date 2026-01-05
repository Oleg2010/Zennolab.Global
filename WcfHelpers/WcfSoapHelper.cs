// Decompiled with JetBrains decompiler
// Type: Global.WcfHelpers.WcfSoapHelper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using NLog;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.Text;
using System.Threading.Tasks;

#nullable disable
namespace Global.WcfHelpers;

public class WcfSoapHelper
{
  private const string COMMON_URL = "https://userarea.zennolab.com/";
  private const string US_URL = "https://userarea-us.zennolab.com/";
  private const string HK_URL = "https://userarea-hk.zennolab.com/";
  private const string RESERVE_URL = "https://userarea.zenno.io/";
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  private readonly string[] _urls;
  private readonly string[] _urlsWithoutHk;
  private readonly Dictionary<string, string> _lastGoodUrls = new Dictionary<string, string>();
  private readonly Dictionary<string, bool> _skipHkUrls = new Dictionary<string, bool>();
  private readonly Dictionary<string, List<string>> _usedUrls = new Dictionary<string, List<string>>();
  private static readonly Lazy<WcfSoapHelper> _instance = new Lazy<WcfSoapHelper>((Func<WcfSoapHelper>) (() => new WcfSoapHelper()));

  private WcfSoapHelper()
  {
    ServicePointManager.DefaultConnectionLimit = Environment.ProcessorCount * 250;
    this._urls = new string[4]
    {
      "https://userarea.zennolab.com/",
      "https://userarea-us.zennolab.com/",
      "https://userarea-hk.zennolab.com/",
      "https://userarea.zenno.io/"
    };
    this._urlsWithoutHk = new string[3]
    {
      "https://userarea.zennolab.com/",
      "https://userarea-us.zennolab.com/",
      "https://userarea.zenno.io/"
    };
    this.FillServerIps();
    this.FillServersPings();
  }

  public static WcfSoapHelper Instance => WcfSoapHelper._instance.Value;

  public List<uint> ServersIps { get; private set; }

  public Dictionary<string, long> ServersPings { get; private set; }

  public string FastPingServer { get; private set; }

  public ClientBase<T> RenewSoapClient<T>(
    ClientBase<T> client,
    Func<string, EndpointAddress, ClientBase<T>> updateClient)
    where T : class
  {
    return this.GetSoapClientImpl<T>(client, updateClient, true);
  }

  public ClientBase<T> GetSoapClient<T>(
    ClientBase<T> client,
    Func<string, EndpointAddress, ClientBase<T>> updateClient)
    where T : class
  {
    return this.GetSoapClientImpl<T>(client, updateClient, false);
  }

  public Tuple<HttpWebRequest, string> RenewWebRequestBinaryClient<T>(
    ClientBase<T> client,
    string serviceName,
    bool preferHttps = false)
    where T : class
  {
    return this.GetWebRequestBinaryClientImpl<T>(client, serviceName, true, preferHttps);
  }

  public Tuple<HttpWebRequest, string> GetWebRequestBinaryClient<T>(
    ClientBase<T> client,
    string serviceName,
    bool preferHttps = false)
    where T : class
  {
    return this.GetWebRequestBinaryClientImpl<T>(client, serviceName, false, preferHttps);
  }

  private ClientBase<T> GetSoapClientImpl<T>(
    ClientBase<T> client,
    Func<string, EndpointAddress, ClientBase<T>> updateClient,
    bool changeUrlFirst)
    where T : class
  {
    Dictionary<string, List<string>> usedUrls = new Dictionary<string, List<string>>()
    {
      {
        client.Endpoint.Name,
        new List<string>()
      }
    };
    ServiceEndpoint serviceEndpoint = client.Endpoint;
    (EndpointAddress newAddress1, bool isHk) = this.ProcessHkCase(serviceEndpoint.Name, serviceEndpoint.Address);
    WcfSoapHelper.UpdateClient<T>(ref client, updateClient, ref serviceEndpoint, newAddress1);
    bool flag = false;
    while (true)
    {
      EndpointAddress newAddress2 = this.ProcessClientUrl(serviceEndpoint.Name, serviceEndpoint.Address, changeUrlFirst, isHk);
      WcfSoapHelper.UpdateClient<T>(ref client, updateClient, ref serviceEndpoint, newAddress2);
      Uri uri = serviceEndpoint.Address.Uri;
      string url = WcfSoapHelper.GetUrl(serviceEndpoint);
      usedUrls[serviceEndpoint.Name].Add(url);
      try
      {
        TimeSpan openTimeout = serviceEndpoint.Binding.OpenTimeout;
        WcfSoapHelper._log.Trace<double, Uri>("Using timeoute {0} for {1}", openTimeout.TotalMilliseconds, uri);
        using (HttpClient httpClient = new HttpClient()
        {
          Timeout = TimeSpan.FromMilliseconds((double) Math.Min(Convert.ToInt32(openTimeout.TotalMilliseconds), 20000))
        })
        {
          HttpResponseMessage result = httpClient.GetAsync(uri).Result;
          if (result.StatusCode == HttpStatusCode.Forbidden)
            flag = true;
          result.EnsureSuccessStatusCode();
          if (result.Content.ReadAsStringAsync().Result.Length == 0)
            throw new Exception("Wrong server answer");
          break;
        }
      }
      catch (Exception ex)
      {
        string[] source = this._skipHkUrls[serviceEndpoint.Name] ? this._urlsWithoutHk : this._urls;
        WcfSoapHelper._log.Debug(ex, "Connection to {0} failed", new object[1]
        {
          (object) uri
        });
        WcfSoapHelper._log.Debug($"Urls: {string.Join(Environment.NewLine, source)}\nUsed urls: {string.Join(Environment.NewLine, WcfSoapHelper.PrintUsedUrls(usedUrls))}\nGlobal used urls: {string.Join(Environment.NewLine, WcfSoapHelper.PrintUsedUrls(this._usedUrls))}");
        if (string.IsNullOrEmpty(((IEnumerable<string>) source).FirstOrDefault<string>((Func<string, bool>) (o => !usedUrls[serviceEndpoint.Name].Contains(o)))))
        {
          if (flag || ex?.InnerException?.InnerException is WebException)
            throw new WcfSoapHelper.AccessForbiddenException();
          throw new Exception("All soap servers are not availiable for " + serviceEndpoint.Name);
        }
        changeUrlFirst = true;
      }
    }
    return client;
  }

  private static void UpdateClient<T>(
    ref ClientBase<T> client,
    Func<string, EndpointAddress, ClientBase<T>> updateClient,
    ref ServiceEndpoint serviceEndpoint,
    EndpointAddress newAddress)
    where T : class
  {
    if (!(newAddress.Uri != serviceEndpoint.Address.Uri))
      return;
    if (updateClient != null)
    {
      client = updateClient(WcfSoapHelper.GetServiceName(serviceEndpoint), newAddress);
      serviceEndpoint = client.Endpoint;
    }
    else
      serviceEndpoint.Address = newAddress;
  }

  private Tuple<HttpWebRequest, string> GetWebRequestBinaryClientImpl<T>(
    ClientBase<T> client,
    string serviceName,
    bool changeUrlFirst,
    bool preferHttps = false)
    where T : class
  {
    Dictionary<string, List<string>> usedUrls = new Dictionary<string, List<string>>()
    {
      {
        client.Endpoint.Name,
        new List<string>()
      }
    };
    ServiceEndpoint serviceEndpoint = client.Endpoint;
    (EndpointAddress endpointAddress1, bool isHk) = this.ProcessHkCase(serviceEndpoint.Name, serviceEndpoint.Address);
    serviceEndpoint.Address = endpointAddress1;
    while (true)
    {
      EndpointAddress endpointAddress2 = this.ProcessClientUrl(serviceEndpoint.Name, serviceEndpoint.Address, changeUrlFirst, isHk);
      serviceEndpoint.Address = endpointAddress2;
      Uri uri = serviceEndpoint.Address.Uri;
      string url = WcfSoapHelper.GetUrl(serviceEndpoint);
      usedUrls[serviceEndpoint.Name].Add(url);
      string uriString = $"{url}Binary/{serviceName}";
      if (!url.Equals("https://userarea-hk.zennolab.com/") && !preferHttps)
        uriString = uriString.Replace("https://", "http://");
      Uri requestUri = new Uri(uriString);
      try
      {
        HttpWebRequest httpWebRequest1 = (HttpWebRequest) WebRequest.Create(requestUri);
        httpWebRequest1.KeepAlive = true;
        httpWebRequest1.ServicePoint.Expect100Continue = false;
        TimeSpan openTimeout = serviceEndpoint.Binding.OpenTimeout;
        WcfSoapHelper._log.Trace<double, Uri>("Using timeoute {0} for {1}", openTimeout.TotalMilliseconds, requestUri);
        httpWebRequest1.Timeout = Convert.ToInt32(openTimeout.TotalMilliseconds);
        HttpWebResponse response = (HttpWebResponse) httpWebRequest1.GetResponse();
        string str = string.Empty;
        using (Stream responseStream = response.GetResponseStream())
        {
          if (responseStream != null)
          {
            using (StreamReader streamReader = new StreamReader(responseStream, Encoding.UTF8))
              str = streamReader.ReadToEnd();
          }
        }
        response.Close();
        if (response.StatusCode == HttpStatusCode.OK)
        {
          HttpWebRequest httpWebRequest2 = (HttpWebRequest) WebRequest.Create(requestUri);
          httpWebRequest2.KeepAlive = false;
          httpWebRequest2.Timeout = Convert.ToInt32(openTimeout.TotalMilliseconds);
          httpWebRequest2.Method = "POST";
          return new Tuple<HttpWebRequest, string>(httpWebRequest2, str);
        }
        httpWebRequest1.Abort();
        throw new Exception(response.StatusCode.ToString());
      }
      catch (Exception ex)
      {
        string[] source = this._skipHkUrls[serviceEndpoint.Name] ? this._urlsWithoutHk : this._urls;
        WcfSoapHelper._log.Debug(ex, "Connection to {0} failed", new object[1]
        {
          (object) requestUri
        });
        WcfSoapHelper._log.Debug($"Urls: {string.Join(Environment.NewLine, source)}\nUsed urls: {string.Join(Environment.NewLine, WcfSoapHelper.PrintUsedUrls(usedUrls))}\nGlobal used urls: {string.Join(Environment.NewLine, WcfSoapHelper.PrintUsedUrls(this._usedUrls))}");
        if (string.IsNullOrEmpty(((IEnumerable<string>) source).FirstOrDefault<string>((Func<string, bool>) (o => !usedUrls[serviceEndpoint.Name].Contains(o)))))
          throw new Exception($"All binary servers are not availiable for {serviceEndpoint.Name}");
        changeUrlFirst = true;
      }
    }
  }

  public async Task<string> GetMainHostForApi(string apiController)
  {
    string mainHostForApi = ConfigurationManager.AppSettings.Get("ApiServer");
    if (mainHostForApi != null)
      return mainHostForApi;
    List<string> stringList = new List<string>()
    {
      "https://userarea-us.zennolab.com/",
      "https://userarea.zennolab.com/"
    };
    foreach (KeyValuePair<string, long> serversPing in this.ServersPings)
    {
      if (serversPing.Value >= long.MaxValue)
        stringList.Remove(serversPing.Key);
    }
    foreach (string server in stringList)
    {
      using (HttpClient http = new HttpClient())
      {
        if ((await http.PostAsync($"{server}api/{apiController}/Test", (HttpContent) new StringContent(string.Empty))).StatusCode == HttpStatusCode.OK)
          return server;
      }
    }
    return "https://userarea-us.zennolab.com/";
  }

  private EndpointAddress ProcessClientUrl(
    string serviceName,
    EndpointAddress address,
    bool changeUrlFirst,
    bool isHk)
  {
    string url = WcfSoapHelper.GetUrl(address);
    if (!this._usedUrls.ContainsKey(serviceName))
      this._usedUrls.Add(serviceName, new List<string>());
    if (!isHk && !url.Equals("https://userarea-hk.zennolab.com/") && !this._usedUrls[serviceName].Contains("https://userarea-hk.zennolab.com/"))
    {
      if (!this._skipHkUrls.ContainsKey(serviceName))
        this._skipHkUrls[serviceName] = true;
    }
    else if (!this._skipHkUrls.ContainsKey(serviceName))
      this._skipHkUrls[serviceName] = false;
    if (!this._usedUrls[serviceName].Contains(url))
      this._usedUrls[serviceName].Add(url);
    if (changeUrlFirst)
    {
      string newUrl1 = (this._skipHkUrls[serviceName] ? (IEnumerable<string>) this._urlsWithoutHk : (IEnumerable<string>) this._urls).FirstOrDefault<string>((Func<string, bool>) (o => !this._usedUrls[serviceName].Contains(o)));
      if (newUrl1 != null)
      {
        address = WcfSoapHelper.UpdateClientUrl(address, newUrl1);
        this._lastGoodUrls[serviceName] = newUrl1;
      }
      else
      {
        int index = Math.Max(0, this._usedUrls[serviceName].IndexOf(url)) + 1;
        if (index >= this._usedUrls[serviceName].Count)
          index = 0;
        string newUrl2 = this._usedUrls[serviceName][index];
        address = WcfSoapHelper.UpdateClientUrl(address, newUrl2);
        this._lastGoodUrls[serviceName] = newUrl2;
      }
    }
    else if (this._lastGoodUrls.ContainsKey(serviceName))
      address = WcfSoapHelper.UpdateClientUrl(address, this._lastGoodUrls[serviceName]);
    else
      this._lastGoodUrls[serviceName] = url;
    return address;
  }

  private static string GetUrl(ServiceEndpoint serviceEndpoint)
  {
    return WcfSoapHelper.GetUrl(serviceEndpoint.Address);
  }

  private static string GetUrl(EndpointAddress address)
  {
    Uri uri = address.Uri;
    return uri.OriginalString.Replace(uri.AbsolutePath, "/");
  }

  private static string GetServiceName(ServiceEndpoint serviceEndpoint)
  {
    return ((IEnumerable<string>) serviceEndpoint.Name.Split('_')).Last<string>();
  }

  private static EndpointAddress UpdateClientUrl(EndpointAddress address, string newUrl)
  {
    return new EndpointAddress(new Uri(newUrl.TrimEnd('/') + address.Uri.AbsolutePath), address.Identity, address.Headers);
  }

  private (EndpointAddress, bool) ProcessHkCase(string serviceName, EndpointAddress address)
  {
    bool flag = false;
    try
    {
      string str = address.Uri.OriginalString.Replace(address.Uri.AbsolutePath, "/");
      if (((IEnumerable<string>) this._urls).Contains<string>(str))
      {
        if (this.FastPingServer != null)
        {
          flag = str.Equals("https://userarea-hk.zennolab.com/");
          if (flag)
          {
            string fastPingServer = this.FastPingServer;
            WcfSoapHelper._log.Trace<string, string>("Using {0} for {1} by ping", fastPingServer, serviceName);
            address = WcfSoapHelper.UpdateClientUrl(address, fastPingServer);
          }
        }
      }
    }
    catch (Exception ex)
    {
      WcfSoapHelper._log.Debug(ex, "Get min ping server error");
    }
    return (address, flag);
  }

  private static string PrintUsedUrls(Dictionary<string, List<string>> usedUrls)
  {
    StringBuilder stringBuilder = new StringBuilder();
    foreach (KeyValuePair<string, List<string>> usedUrl in usedUrls)
      stringBuilder.AppendFormat("Key: {0} Values: {1} \r\n", (object) usedUrl.Key, (object) string.Join("; ", (IEnumerable<string>) usedUrl.Value));
    return stringBuilder.ToString();
  }

  private void FillServerIps()
  {
    try
    {
      this.ServersIps = new List<uint>();
      this.AddServerIps(Dns.GetHostEntry(new Uri("https://userarea.zennolab.com/").DnsSafeHost));
      this.AddServerIps(Dns.GetHostEntry(new Uri("https://userarea-us.zennolab.com/").DnsSafeHost));
      this.AddServerIps(Dns.GetHostEntry(new Uri("https://userarea-hk.zennolab.com/").DnsSafeHost));
    }
    catch (Exception ex)
    {
      WcfSoapHelper._log.Debug(ex, "Error in WcfSoapHelper.FillServerIps");
    }
  }

  private void FillServersPings()
  {
    try
    {
      WcfSoapHelper._log.Trace("FillServersPings begin");
      Dictionary<string, long> serversPingsSoap = new Dictionary<string, long>();
      Parallel.ForEach<string>((IEnumerable<string>) this._urls, (Action<string>) (server =>
      {
        long ping = this.GetPing(server);
        WcfSoapHelper._log.Trace<string, long>("FillServersPings: {0} ping {1}", server, ping);
        lock (serversPingsSoap)
          serversPingsSoap.Add(server, ping);
      }));
      this.ServersPings = new Dictionary<string, long>((IDictionary<string, long>) serversPingsSoap);
      if (serversPingsSoap["https://userarea.zennolab.com/"] != long.MaxValue)
        serversPingsSoap.Remove("https://userarea-us.zennolab.com/");
      else
        WcfSoapHelper._log.Trace("FillServersPings: {0} is not available", "https://userarea.zennolab.com/");
      KeyValuePair<string, long> keyValuePair = serversPingsSoap.OrderBy<KeyValuePair<string, long>, long>((Func<KeyValuePair<string, long>, long>) (l => l.Value)).First<KeyValuePair<string, long>>();
      if (keyValuePair.Value != long.MaxValue)
      {
        this.FastPingServer = keyValuePair.Key;
        WcfSoapHelper._log.Trace("FillServersPings: FastPingServer is {0}", this.FastPingServer);
      }
      else
        WcfSoapHelper._log.Trace("FillServersPings: FastPingServer was not found");
      WcfSoapHelper._log.Trace("FillServersPings end");
    }
    catch (Exception ex)
    {
      WcfSoapHelper._log.Debug(ex, "Error in WcfSoapHelper.FillServersPings");
    }
  }

  private long GetPing(string url)
  {
    try
    {
      PingReply pingReply = new Ping().Send(new Uri(url).Host);
      return pingReply == null || pingReply.Status != IPStatus.Success ? long.MaxValue : pingReply.RoundtripTime;
    }
    catch (Exception ex)
    {
      WcfSoapHelper._log.Trace(ex, "GetPing problem ({0})", new object[1]
      {
        (object) url
      });
      return long.MaxValue;
    }
  }

  private void AddServerIps(IPHostEntry hostEntry)
  {
    foreach (IPAddress address in hostEntry.AddressList)
    {
      uint uint32 = BitConverter.ToUInt32(address.GetAddressBytes(), 0);
      if (!this.ServersIps.Contains(uint32))
        this.ServersIps.Add(uint32);
    }
  }

  public class AccessForbiddenException : Exception
  {
  }
}
