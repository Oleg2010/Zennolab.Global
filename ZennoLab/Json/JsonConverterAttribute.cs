// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.JsonConverterAttribute
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.ZennoLab.Json;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Interface | AttributeTargets.Parameter, AllowMultiple = false)]
public sealed class JsonConverterAttribute : Attribute
{
  private readonly Type _converterType;

  public Type ConverterType => this._converterType;

  public object[] ConverterParameters { get; private set; }

  public JsonConverterAttribute(Type converterType)
  {
    this._converterType = converterType ?? throw new ArgumentNullException(nameof (converterType));
  }

  public JsonConverterAttribute(Type converterType, params object[] converterParameters)
    : this(converterType)
  {
    this.ConverterParameters = converterParameters;
  }
}
