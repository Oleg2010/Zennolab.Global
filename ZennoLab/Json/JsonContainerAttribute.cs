// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.JsonContainerAttribute
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.ZennoLab.Json;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = false)]
public abstract class JsonContainerAttribute : Attribute
{
  internal bool? _isReference;
  internal bool? _itemIsReference;
  internal ReferenceLoopHandling? _itemReferenceLoopHandling;
  internal TypeNameHandling? _itemTypeNameHandling;

  public string Id { get; set; }

  public string Title { get; set; }

  public string Description { get; set; }

  public Type ItemConverterType { get; set; }

  public object[] ItemConverterParameters { get; set; }

  public bool IsReference
  {
    get => this._isReference.GetValueOrDefault();
    set => this._isReference = new bool?(value);
  }

  public bool ItemIsReference
  {
    get => this._itemIsReference.GetValueOrDefault();
    set => this._itemIsReference = new bool?(value);
  }

  public ReferenceLoopHandling ItemReferenceLoopHandling
  {
    get => this._itemReferenceLoopHandling.GetValueOrDefault();
    set => this._itemReferenceLoopHandling = new ReferenceLoopHandling?(value);
  }

  public TypeNameHandling ItemTypeNameHandling
  {
    get => this._itemTypeNameHandling.GetValueOrDefault();
    set => this._itemTypeNameHandling = new TypeNameHandling?(value);
  }

  protected JsonContainerAttribute()
  {
  }

  protected JsonContainerAttribute(string id) => this.Id = id;
}
