// Decompiled with JetBrains decompiler
// Type: Global.Http.IHttpExecutorHost
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.ServiceModel;
using ZennoLab.EventArguments.TrafficMonitor;
using ZennoLab.InterfacesLibrary;

#nullable disable
namespace Global.Http;

[ServiceContract]
public interface IHttpExecutorHost : IWcfService
{
  [OperationContract]
  void ConnectToWorker(string guid);

  [OperationContract]
  void OnRequestNotify(RequestNotifyEventArgs e);

  [OperationContract]
  void OnResponseNotify(ResponseNotifyEventArgs e);

  [OperationContract]
  void SetResult(
    Guid guid,
    string result,
    byte[] bytes,
    int respCode,
    bool timeoutExpired,
    string cookie,
    string error,
    byte[] cookieBytes);
}
