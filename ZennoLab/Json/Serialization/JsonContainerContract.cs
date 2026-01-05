// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Serialization.JsonContainerContract
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Utilities;
using System;

#nullable disable
namespace Global.ZennoLab.Json.Serialization;

public class JsonContainerContract : JsonContract
{
  private JsonContract _itemContract;
  private JsonContract _finalItemContract;

  internal JsonContract ItemContract
  {
    get => this._itemContract;
    set
    {
      this._itemContract = value;
      if (this._itemContract != null)
        this._finalItemContract = this._itemContract.UnderlyingType.IsSealed() ? this._itemContract : (JsonContract) null;
      else
        this._finalItemContract = (JsonContract) null;
    }
  }

  internal JsonContract FinalItemContract => this._finalItemContract;

  public JsonConverter ItemConverter { get; set; }

  public bool? ItemIsReference { get; set; }

  public ReferenceLoopHandling? ItemReferenceLoopHandling { get; set; }

  public TypeNameHandling? ItemTypeNameHandling { get; set; }

  internal JsonContainerContract(Type underlyingType)
    : base(underlyingType)
  {
    JsonContainerAttribute cachedAttribute = JsonTypeReflector.GetCachedAttribute<JsonContainerAttribute>((object) underlyingType);
    if (cachedAttribute == null)
      return;
    if (cachedAttribute.ItemConverterType != (Type) null)
      this.ItemConverter = JsonTypeReflector.CreateJsonConverterInstance(cachedAttribute.ItemConverterType, cachedAttribute.ItemConverterParameters);
    this.ItemIsReference = cachedAttribute._itemIsReference;
    this.ItemReferenceLoopHandling = cachedAttribute._itemReferenceLoopHandling;
    this.ItemTypeNameHandling = cachedAttribute._itemTypeNameHandling;
  }
}
