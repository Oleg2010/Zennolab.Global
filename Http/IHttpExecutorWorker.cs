// Decompiled with JetBrains decompiler
// Type: Global.Http.IHttpExecutorWorker
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.Browser;
using System;
using System.ServiceModel;
using ZennoLab.InterfacesLibrary;

#nullable disable
namespace Global.Http;

[ServiceContract]
public interface IHttpExecutorWorker : IWcfService
{
  [OperationContract]
  uint DownloadDirectly(
    ParseData data,
    Guid guid,
    bool needThread = false,
    bool needDoEvents = false,
    Func<bool> checkFunc = null,
    bool useLegacyMultipartHandler = true);

  [OperationContract]
  void EnablePool(int threadId);

  [OperationContract]
  void ClosePool(int threadId);

  [OperationContract]
  (uint WorkerId, bool ShouldReboot) GetStatus();
}
