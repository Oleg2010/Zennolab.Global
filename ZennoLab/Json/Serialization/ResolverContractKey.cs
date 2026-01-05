// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Serialization.ResolverContractKey
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.ZennoLab.Json.Serialization;

internal struct ResolverContractKey(Type resolverType, Type contractType) : 
  IEquatable<ResolverContractKey>
{
  private readonly Type _resolverType = resolverType;
  private readonly Type _contractType = contractType;

  public override int GetHashCode()
  {
    return this._resolverType.GetHashCode() ^ this._contractType.GetHashCode();
  }

  public override bool Equals(object obj) => obj is ResolverContractKey other && this.Equals(other);

  public bool Equals(ResolverContractKey other)
  {
    return this._resolverType == other._resolverType && this._contractType == other._contractType;
  }
}
