// Decompiled with JetBrains decompiler
// Type: Global.Args.IntegrationProxyOptions
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using ZennoLab.InterfacesLibrary.Enums.Integration;

#nullable disable
namespace Global.Args;

public class IntegrationProxyOptions : IEquatable<IntegrationProxyOptions>
{
  public IntegrationProxyUsageKind ProxyUsageKind { get; set; }

  public string ProxyOverride { get; set; }

  public override bool Equals(object obj) => this.Equals(obj as IntegrationProxyOptions);

  public bool Equals(IntegrationProxyOptions p)
  {
    if ((object) p == null)
      return false;
    if ((object) this == (object) p)
      return true;
    return !(this.GetType() != p.GetType()) && this.ProxyUsageKind == p.ProxyUsageKind && this.ProxyOverride == p.ProxyOverride;
  }

  public override int GetHashCode() => (this.ProxyUsageKind, this.ProxyOverride).GetHashCode();

  public static bool operator ==(IntegrationProxyOptions lhs, IntegrationProxyOptions rhs)
  {
    if ((object) lhs != null)
      return lhs.Equals(rhs);
    return (object) rhs == null;
  }

  public static bool operator !=(IntegrationProxyOptions lhs, IntegrationProxyOptions rhs)
  {
    return !(lhs == rhs);
  }
}
