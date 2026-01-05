// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Serialization.JsonArrayContract
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;

#nullable disable
namespace Global.ZennoLab.Json.Serialization;

public class JsonArrayContract : JsonContainerContract
{
  private readonly Type _genericCollectionDefinitionType;
  private Type _genericWrapperType;
  private ObjectConstructor<object> _genericWrapperCreator;
  private Func<object> _genericTemporaryCollectionCreator;
  private readonly ConstructorInfo _parameterizedConstructor;
  private ObjectConstructor<object> _parameterizedCreator;
  private ObjectConstructor<object> _overrideCreator;

  public Type CollectionItemType { get; private set; }

  public bool IsMultidimensionalArray { get; private set; }

  internal bool IsArray { get; private set; }

  internal bool ShouldCreateWrapper { get; private set; }

  internal bool CanDeserialize { get; private set; }

  internal ObjectConstructor<object> ParameterizedCreator
  {
    get
    {
      if (this._parameterizedCreator == null)
        this._parameterizedCreator = JsonTypeReflector.ReflectionDelegateFactory.CreateParameterizedConstructor((MethodBase) this._parameterizedConstructor);
      return this._parameterizedCreator;
    }
  }

  public ObjectConstructor<object> OverrideCreator
  {
    get => this._overrideCreator;
    set
    {
      this._overrideCreator = value;
      this.CanDeserialize = true;
    }
  }

  public bool HasParameterizedCreator { get; set; }

  internal bool HasParameterizedCreatorInternal
  {
    get
    {
      return this.HasParameterizedCreator || this._parameterizedCreator != null || this._parameterizedConstructor != (ConstructorInfo) null;
    }
  }

  public JsonArrayContract(Type underlyingType)
    : base(underlyingType)
  {
    this.ContractType = JsonContractType.Array;
    this.IsArray = this.CreatedType.IsArray;
    bool flag;
    if (this.IsArray)
    {
      this.CollectionItemType = ReflectionUtils.GetCollectionItemType(this.UnderlyingType);
      this.IsReadOnlyOrFixedSize = true;
      this._genericCollectionDefinitionType = typeof (List<>).MakeGenericType(this.CollectionItemType);
      flag = true;
      this.IsMultidimensionalArray = this.IsArray && this.UnderlyingType.GetArrayRank() > 1;
    }
    else if (typeof (IList).IsAssignableFrom(underlyingType))
    {
      this.CollectionItemType = !ReflectionUtils.ImplementsGenericDefinition(underlyingType, typeof (ICollection<>), out this._genericCollectionDefinitionType) ? ReflectionUtils.GetCollectionItemType(underlyingType) : this._genericCollectionDefinitionType.GetGenericArguments()[0];
      if (underlyingType == typeof (IList))
        this.CreatedType = typeof (List<object>);
      if (this.CollectionItemType != (Type) null)
        this._parameterizedConstructor = CollectionUtils.ResolveEnumerableCollectionConstructor(underlyingType, this.CollectionItemType);
      this.IsReadOnlyOrFixedSize = ReflectionUtils.InheritsGenericDefinition(underlyingType, typeof (ReadOnlyCollection<>));
      flag = true;
    }
    else if (ReflectionUtils.ImplementsGenericDefinition(underlyingType, typeof (ICollection<>), out this._genericCollectionDefinitionType))
    {
      this.CollectionItemType = this._genericCollectionDefinitionType.GetGenericArguments()[0];
      if (ReflectionUtils.IsGenericDefinition(underlyingType, typeof (ICollection<>)) || ReflectionUtils.IsGenericDefinition(underlyingType, typeof (IList<>)))
        this.CreatedType = typeof (List<>).MakeGenericType(this.CollectionItemType);
      if (ReflectionUtils.IsGenericDefinition(underlyingType, typeof (ISet<>)))
        this.CreatedType = typeof (HashSet<>).MakeGenericType(this.CollectionItemType);
      this._parameterizedConstructor = CollectionUtils.ResolveEnumerableCollectionConstructor(underlyingType, this.CollectionItemType);
      flag = true;
      this.ShouldCreateWrapper = true;
    }
    else
    {
      Type implementingType;
      if (ReflectionUtils.ImplementsGenericDefinition(underlyingType, typeof (IEnumerable<>), out implementingType))
      {
        this.CollectionItemType = implementingType.GetGenericArguments()[0];
        if (ReflectionUtils.IsGenericDefinition(this.UnderlyingType, typeof (IEnumerable<>)))
          this.CreatedType = typeof (List<>).MakeGenericType(this.CollectionItemType);
        this._parameterizedConstructor = CollectionUtils.ResolveEnumerableCollectionConstructor(underlyingType, this.CollectionItemType);
        if (!this.HasParameterizedCreatorInternal && underlyingType.Name == "FSharpList`1")
        {
          FSharpUtils.EnsureInitialized(underlyingType.Assembly());
          this._parameterizedCreator = FSharpUtils.CreateSeq(this.CollectionItemType);
        }
        if (underlyingType.IsGenericType() && underlyingType.GetGenericTypeDefinition() == typeof (IEnumerable<>))
        {
          this._genericCollectionDefinitionType = implementingType;
          this.IsReadOnlyOrFixedSize = false;
          this.ShouldCreateWrapper = false;
          flag = true;
        }
        else
        {
          this._genericCollectionDefinitionType = typeof (List<>).MakeGenericType(this.CollectionItemType);
          this.IsReadOnlyOrFixedSize = true;
          this.ShouldCreateWrapper = true;
          flag = this.HasParameterizedCreatorInternal;
        }
      }
      else
      {
        flag = false;
        this.ShouldCreateWrapper = true;
      }
    }
    this.CanDeserialize = flag;
  }

  internal IWrappedCollection CreateWrapper(object list)
  {
    if (this._genericWrapperCreator == null)
    {
      this._genericWrapperType = typeof (CollectionWrapper<>).MakeGenericType(this.CollectionItemType);
      Type type;
      if (ReflectionUtils.InheritsGenericDefinition(this._genericCollectionDefinitionType, typeof (List<>)) || this._genericCollectionDefinitionType.GetGenericTypeDefinition() == typeof (IEnumerable<>))
        type = typeof (ICollection<>).MakeGenericType(this.CollectionItemType);
      else
        type = this._genericCollectionDefinitionType;
      this._genericWrapperCreator = JsonTypeReflector.ReflectionDelegateFactory.CreateParameterizedConstructor((MethodBase) this._genericWrapperType.GetConstructor(new Type[1]
      {
        type
      }));
    }
    return (IWrappedCollection) this._genericWrapperCreator(list);
  }

  internal IList CreateTemporaryCollection()
  {
    if (this._genericTemporaryCollectionCreator == null)
      this._genericTemporaryCollectionCreator = JsonTypeReflector.ReflectionDelegateFactory.CreateDefaultConstructor<object>(typeof (List<>).MakeGenericType(this.IsMultidimensionalArray || this.CollectionItemType == (Type) null ? typeof (object) : this.CollectionItemType));
    return (IList) this._genericTemporaryCollectionCreator();
  }
}
