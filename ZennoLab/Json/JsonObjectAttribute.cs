// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.JsonObjectAttribute
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.ZennoLab.Json;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface, AllowMultiple = false)]
public sealed class JsonObjectAttribute : JsonContainerAttribute
{
  private MemberSerialization _memberSerialization;
  internal Required? _itemRequired;

  public MemberSerialization MemberSerialization
  {
    get => this._memberSerialization;
    set => this._memberSerialization = value;
  }

  public Required ItemRequired
  {
    get => this._itemRequired.GetValueOrDefault();
    set => this._itemRequired = new Required?(value);
  }

  public JsonObjectAttribute()
  {
  }

  public JsonObjectAttribute(MemberSerialization memberSerialization)
  {
    this.MemberSerialization = memberSerialization;
  }

  public JsonObjectAttribute(string id)
    : base(id)
  {
  }
}
