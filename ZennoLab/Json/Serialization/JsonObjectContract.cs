// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Serialization.JsonObjectContract
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Linq;
using Global.ZennoLab.Json.Utilities;
using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security;

#nullable disable
namespace Global.ZennoLab.Json.Serialization;

public class JsonObjectContract : JsonContainerContract
{
  internal bool ExtensionDataIsJToken;
  private bool? _hasRequiredOrDefaultValueProperties;
  private ConstructorInfo _parametrizedConstructor;
  private ConstructorInfo _overrideConstructor;
  private ObjectConstructor<object> _overrideCreator;
  private ObjectConstructor<object> _parameterizedCreator;
  private JsonPropertyCollection _creatorParameters;
  private Type _extensionDataValueType;

  public MemberSerialization MemberSerialization { get; set; }

  public Required? ItemRequired { get; set; }

  public JsonPropertyCollection Properties { get; private set; }

  [Obsolete("ConstructorParameters is obsolete. Use CreatorParameters instead.")]
  public JsonPropertyCollection ConstructorParameters => this.CreatorParameters;

  public JsonPropertyCollection CreatorParameters
  {
    get
    {
      if (this._creatorParameters == null)
        this._creatorParameters = new JsonPropertyCollection(this.UnderlyingType);
      return this._creatorParameters;
    }
  }

  [Obsolete("OverrideConstructor is obsolete. Use OverrideCreator instead.")]
  public ConstructorInfo OverrideConstructor
  {
    get => this._overrideConstructor;
    set
    {
      this._overrideConstructor = value;
      this._overrideCreator = value != (ConstructorInfo) null ? JsonTypeReflector.ReflectionDelegateFactory.CreateParameterizedConstructor((MethodBase) value) : (ObjectConstructor<object>) null;
    }
  }

  [Obsolete("ParametrizedConstructor is obsolete. Use OverrideCreator instead.")]
  public ConstructorInfo ParametrizedConstructor
  {
    get => this._parametrizedConstructor;
    set
    {
      this._parametrizedConstructor = value;
      this._parameterizedCreator = value != (ConstructorInfo) null ? JsonTypeReflector.ReflectionDelegateFactory.CreateParameterizedConstructor((MethodBase) value) : (ObjectConstructor<object>) null;
    }
  }

  public ObjectConstructor<object> OverrideCreator
  {
    get => this._overrideCreator;
    set
    {
      this._overrideCreator = value;
      this._overrideConstructor = (ConstructorInfo) null;
    }
  }

  internal ObjectConstructor<object> ParameterizedCreator => this._parameterizedCreator;

  public ExtensionDataSetter ExtensionDataSetter { get; set; }

  public ExtensionDataGetter ExtensionDataGetter { get; set; }

  public Type ExtensionDataValueType
  {
    get => this._extensionDataValueType;
    set
    {
      this._extensionDataValueType = value;
      this.ExtensionDataIsJToken = value != (Type) null && typeof (JToken).IsAssignableFrom(value);
    }
  }

  internal bool HasRequiredOrDefaultValueProperties
  {
    get
    {
      if (!this._hasRequiredOrDefaultValueProperties.HasValue)
      {
        this._hasRequiredOrDefaultValueProperties = new bool?(false);
        if ((this.ItemRequired ?? Required.Default) != Required.Default)
        {
          this._hasRequiredOrDefaultValueProperties = new bool?(true);
        }
        else
        {
          foreach (JsonProperty property in (Collection<JsonProperty>) this.Properties)
          {
            if (property.Required == Required.Default)
            {
              DefaultValueHandling? defaultValueHandling = property.DefaultValueHandling;
              if ((defaultValueHandling.HasValue ? new DefaultValueHandling?(defaultValueHandling.GetValueOrDefault() & DefaultValueHandling.Populate) : new DefaultValueHandling?()).GetValueOrDefault() != DefaultValueHandling.Populate)
                continue;
            }
            this._hasRequiredOrDefaultValueProperties = new bool?(true);
            break;
          }
        }
      }
      return this._hasRequiredOrDefaultValueProperties.GetValueOrDefault();
    }
  }

  public JsonObjectContract(Type underlyingType)
    : base(underlyingType)
  {
    this.ContractType = JsonContractType.Object;
    this.Properties = new JsonPropertyCollection(this.UnderlyingType);
  }

  [SecuritySafeCritical]
  internal object GetUninitializedObject()
  {
    if (!JsonTypeReflector.FullyTrusted)
      throw new JsonException("Insufficient permissions. Creating an uninitialized '{0}' type requires full trust.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) this.NonNullableUnderlyingType));
    return FormatterServices.GetUninitializedObject(this.NonNullableUnderlyingType);
  }
}
