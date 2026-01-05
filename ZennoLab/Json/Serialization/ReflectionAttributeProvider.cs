// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Serialization.ReflectionAttributeProvider
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Utilities;
using System;
using System.Collections.Generic;

#nullable disable
namespace Global.ZennoLab.Json.Serialization;

public class ReflectionAttributeProvider : IAttributeProvider
{
  private readonly object _attributeProvider;

  public ReflectionAttributeProvider(object attributeProvider)
  {
    ValidationUtils.ArgumentNotNull(attributeProvider, nameof (attributeProvider));
    this._attributeProvider = attributeProvider;
  }

  public IList<Attribute> GetAttributes(bool inherit)
  {
    return (IList<Attribute>) ReflectionUtils.GetAttributes(this._attributeProvider, (Type) null, inherit);
  }

  public IList<Attribute> GetAttributes(Type attributeType, bool inherit)
  {
    return (IList<Attribute>) ReflectionUtils.GetAttributes(this._attributeProvider, attributeType, inherit);
  }
}
