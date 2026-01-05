// Decompiled with JetBrains decompiler
// Type: Global.Browser.ParseData
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Runtime.Serialization;
using System.Threading;
using ZennoLab.InterfacesLibrary.Enums.Http;
using ZennoLab.InterfacesLibrary.ProjectModel;

#nullable disable
namespace Global.Browser;

[DataContract]
public class ParseData
{
  [DataMember]
  public int Index { get; set; }

  [DataMember]
  public string TargetAddress { get; set; }

  [DataMember]
  public int Timeout { get; set; }

  [DataMember]
  public int Responce { get; set; }

  [DataMember]
  public HttpMethod HttpMethod { get; set; }

  [DataMember]
  public string Content { get; set; }

  [DataMember]
  public byte[] BytesContent { get; set; }

  [DataMember]
  public string ProxyAddress { get; set; }

  [DataMember]
  public int ProxyPort { get; set; }

  [DataMember]
  public ProxyProtocolV4 ProxyProtocol { get; set; }

  [DataMember]
  public bool ProxyRequiresAuthorization { get; set; }

  [DataMember]
  public string ProxyLogin { get; set; }

  [DataMember]
  public string ProxyPassword { get; set; }

  [DataMember]
  public string Encoding { get; set; }

  [DataMember]
  public string ContentPostingType { get; set; }

  [DataMember]
  public string Cookies { get; set; }

  public ICookieContainer CookieContainer { get; set; }

  [DataMember]
  public byte[] CookieContainerSerialized { get; set; }

  [DataMember]
  public string CookieFile { get; set; }

  [DataMember]
  public string UserAgent { get; set; }

  [DataMember]
  public bool UseRedirect { get; set; }

  [DataMember]
  public bool UseOriginalUrl { get; set; }

  [DataMember]
  public int RedirectCount { get; set; }

  [DataMember]
  public string[] AdditionalHeaders { get; set; }

  [DataMember]
  public string DownloadsPath { get; set; }

  [DataMember]
  public bool NeedReturnResultBytes { get; set; }

  [DataMember]
  public bool NeedReturnResultCookie { get; set; }

  [DataMember]
  public bool IgnoreObserverEvents { get; set; }

  [DataMember]
  public bool IsAborted { get; set; }

  [DataMember]
  public bool RemoveDefaultHeaders { get; set; }

  [DataMember]
  public HttpClientSettings HttpClientSetting { get; set; }

  [DataMember]
  public long? MaxContentLength { get; set; }

  [DataMember]
  public int ThreadId { get; set; }

  public ParseData()
  {
    this.Index = -1;
    this.TargetAddress = string.Empty;
    this.Timeout = 15000;
    this.Responce = 1;
    this.HttpMethod = HttpMethod.GET;
    this.ProxyAddress = string.Empty;
    this.ProxyPort = 0;
    this.ProxyProtocol = ProxyProtocolV4.HTTP;
    this.ProxyRequiresAuthorization = false;
    this.ProxyLogin = string.Empty;
    this.ProxyPassword = string.Empty;
    this.Encoding = "utf-8";
    this.ContentPostingType = "application/x-www-form-urlencoded";
    this.UserAgent = "Mozilla/5.0 (Windows NT 10.0; WOW64; rv:45.0) Gecko/20100101 Firefox/45.0";
    this.Cookies = "";
    this.CookieFile = "";
    this.UseRedirect = true;
    this.RedirectCount = 5;
    this.AdditionalHeaders = (string[]) null;
    this.DownloadsPath = (string) null;
    this.NeedReturnResultBytes = false;
    this.NeedReturnResultCookie = false;
    this.BytesContent = (byte[]) null;
    this.UseOriginalUrl = false;
    this.IgnoreObserverEvents = false;
    this.CookieContainer = (ICookieContainer) null;
    this.RemoveDefaultHeaders = false;
    this.HttpClientSetting = HttpClientSettings.UNKNOWN;
    this.MaxContentLength = new long?();
  }

  public void BeforeTransfer(bool invokeCallbackEvents)
  {
    this.ThreadId = Thread.CurrentThread.ManagedThreadId;
    this.CookieContainer?.Refresh();
    this.CookieContainerSerialized = this.CookieContainer?.Export();
    this.IgnoreObserverEvents |= !invokeCallbackEvents;
  }

  public void AfterTransfer(byte[] cookieBytes)
  {
    if (this.CookieContainer == null || cookieBytes == null)
      return;
    this.CookieContainer.Import(cookieBytes);
  }

  public void AfterTransfer()
  {
    if (this.CookieContainerSerialized == null)
      return;
    this.CookieContainer = (ICookieContainer) new CookieContainerBase();
    this.CookieContainer.Import(this.CookieContainerSerialized);
  }
}
