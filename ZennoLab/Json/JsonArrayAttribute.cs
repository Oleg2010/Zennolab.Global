// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.JsonArrayAttribute
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.ZennoLab.Json;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false)]
public sealed class JsonArrayAttribute : JsonContainerAttribute
{
  private bool _allowNullItems;

  public bool AllowNullItems
  {
    get => this._allowNullItems;
    set => this._allowNullItems = value;
  }

  public JsonArrayAttribute()
  {
  }

  public JsonArrayAttribute(bool allowNullItems) => this._allowNullItems = allowNullItems;

  public JsonArrayAttribute(string id)
    : base(id)
  {
  }
}
