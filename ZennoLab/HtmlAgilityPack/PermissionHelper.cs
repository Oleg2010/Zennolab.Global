// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.HtmlAgilityPack.PermissionHelper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Net;
using System.Security;
using System.Security.Permissions;

#nullable disable
namespace Global.Zennolab.HtmlAgilityPack;

public class PermissionHelper : IPermissionHelper
{
  public bool GetIsRegistryAvailable()
  {
    return SecurityManager.IsGranted((IPermission) new RegistryPermission(PermissionState.Unrestricted));
  }

  public bool GetIsDnsAvailable()
  {
    return SecurityManager.IsGranted((IPermission) new DnsPermission(PermissionState.Unrestricted));
  }
}
