// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Serialization.JsonProperty
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Utilities;
using System;

#nullable disable
namespace Global.ZennoLab.Json.Serialization;

public class JsonProperty
{
  internal Required? _required;
  internal bool _hasExplicitDefaultValue;
  private object _defaultValue;
  private bool _hasGeneratedDefaultValue;
  private string _propertyName;
  internal bool _skipPropertyNameEscape;
  private Type _propertyType;

  internal JsonContract PropertyContract { get; set; }

  public string PropertyName
  {
    get => this._propertyName;
    set
    {
      this._propertyName = value;
      this._skipPropertyNameEscape = !JavaScriptUtils.ShouldEscapeJavaScriptString(this._propertyName, JavaScriptUtils.HtmlCharEscapeFlags);
    }
  }

  public Type DeclaringType { get; set; }

  public int? Order { get; set; }

  public string UnderlyingName { get; set; }

  public IValueProvider ValueProvider { get; set; }

  public IAttributeProvider AttributeProvider { get; set; }

  public Type PropertyType
  {
    get => this._propertyType;
    set
    {
      if (!(this._propertyType != value))
        return;
      this._propertyType = value;
      this._hasGeneratedDefaultValue = false;
    }
  }

  public JsonConverter Converter { get; set; }

  public JsonConverter MemberConverter { get; set; }

  public bool Ignored { get; set; }

  public bool Readable { get; set; }

  public bool Writable { get; set; }

  public bool HasMemberAttribute { get; set; }

  public object DefaultValue
  {
    get => !this._hasExplicitDefaultValue ? (object) null : this._defaultValue;
    set
    {
      this._hasExplicitDefaultValue = true;
      this._defaultValue = value;
    }
  }

  internal object GetResolvedDefaultValue()
  {
    if (this._propertyType == (Type) null)
      return (object) null;
    if (!this._hasExplicitDefaultValue && !this._hasGeneratedDefaultValue)
    {
      this._defaultValue = ReflectionUtils.GetDefaultValue(this.PropertyType);
      this._hasGeneratedDefaultValue = true;
    }
    return this._defaultValue;
  }

  public Required Required
  {
    get => this._required.GetValueOrDefault();
    set => this._required = new Required?(value);
  }

  public bool? IsReference { get; set; }

  public Global.ZennoLab.Json.NullValueHandling? NullValueHandling { get; set; }

  public Global.ZennoLab.Json.DefaultValueHandling? DefaultValueHandling { get; set; }

  public Global.ZennoLab.Json.ReferenceLoopHandling? ReferenceLoopHandling { get; set; }

  public Global.ZennoLab.Json.ObjectCreationHandling? ObjectCreationHandling { get; set; }

  public Global.ZennoLab.Json.TypeNameHandling? TypeNameHandling { get; set; }

  public Predicate<object> ShouldSerialize { get; set; }

  public Predicate<object> ShouldDeserialize { get; set; }

  public Predicate<object> GetIsSpecified { get; set; }

  public Action<object, object> SetIsSpecified { get; set; }

  public override string ToString() => this.PropertyName;

  public JsonConverter ItemConverter { get; set; }

  public bool? ItemIsReference { get; set; }

  public Global.ZennoLab.Json.TypeNameHandling? ItemTypeNameHandling { get; set; }

  public Global.ZennoLab.Json.ReferenceLoopHandling? ItemReferenceLoopHandling { get; set; }

  internal void WritePropertyName(JsonWriter writer)
  {
    if (this._skipPropertyNameEscape)
      writer.WritePropertyName(this.PropertyName, false);
    else
      writer.WritePropertyName(this.PropertyName);
  }
}
