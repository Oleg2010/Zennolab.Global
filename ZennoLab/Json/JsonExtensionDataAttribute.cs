// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.JsonExtensionDataAttribute
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.ZennoLab.Json;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
public class JsonExtensionDataAttribute : Attribute
{
  public bool WriteData { get; set; }

  public bool ReadData { get; set; }

  public JsonExtensionDataAttribute()
  {
    this.WriteData = true;
    this.ReadData = true;
  }
}
