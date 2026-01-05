// Decompiled with JetBrains decompiler
// Type: Global.Args.InstanceStartParamsEventArgsFactory
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using ZennoLab.InterfacesLibrary.Enums.Browser;

#nullable disable
namespace Global.Args;

public static class InstanceStartParamsEventArgsFactory
{
  public static InstanceStartParamsEventArgs Create(BrowserType browserType, bool useProfile)
  {
    switch (browserType)
    {
      case BrowserType.WithoutBrowser:
        return new InstanceStartParamsEventArgs()
        {
          Type = browserType,
          UseProfile = useProfile
        };
      case BrowserType.Firefox45:
      case BrowserType.Firefox52:
      case BrowserType.Firefox52x64:
      case BrowserType.Chrome:
      case BrowserType.Chromium:
        InstanceStartParamsWithArgsEventArgs withArgsEventArgs = new InstanceStartParamsWithArgsEventArgs();
        withArgsEventArgs.Type = browserType;
        withArgsEventArgs.UseProfile = useProfile;
        return (InstanceStartParamsEventArgs) withArgsEventArgs;
      case BrowserType.ChromiumFromZB:
        InstanceStartParamsWithIntegrationEventArgs integrationEventArgs = new InstanceStartParamsWithIntegrationEventArgs();
        integrationEventArgs.Type = browserType;
        integrationEventArgs.UseProfile = useProfile;
        return (InstanceStartParamsEventArgs) integrationEventArgs;
      default:
        throw new ArgumentException("Wrong browser type", nameof (browserType));
    }
  }
}
