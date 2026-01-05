// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Utilities.ReflectionDelegateFactory
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Serialization;
using System;
using System.Globalization;
using System.Reflection;

#nullable disable
namespace Global.ZennoLab.Json.Utilities;

internal abstract class ReflectionDelegateFactory
{
  public Func<T, object> CreateGet<T>(MemberInfo memberInfo)
  {
    PropertyInfo propertyInfo = memberInfo as PropertyInfo;
    if (propertyInfo != (PropertyInfo) null)
      return this.CreateGet<T>(propertyInfo);
    FieldInfo fieldInfo = memberInfo as FieldInfo;
    return fieldInfo != (FieldInfo) null ? this.CreateGet<T>(fieldInfo) : throw new Exception("Could not create getter for {0}.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) memberInfo));
  }

  public Action<T, object> CreateSet<T>(MemberInfo memberInfo)
  {
    PropertyInfo propertyInfo = memberInfo as PropertyInfo;
    if (propertyInfo != (PropertyInfo) null)
      return this.CreateSet<T>(propertyInfo);
    FieldInfo fieldInfo = memberInfo as FieldInfo;
    return fieldInfo != (FieldInfo) null ? this.CreateSet<T>(fieldInfo) : throw new Exception("Could not create setter for {0}.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) memberInfo));
  }

  public abstract MethodCall<T, object> CreateMethodCall<T>(MethodBase method);

  public abstract ObjectConstructor<object> CreateParameterizedConstructor(MethodBase method);

  public abstract Func<T> CreateDefaultConstructor<T>(Type type);

  public abstract Func<T, object> CreateGet<T>(PropertyInfo propertyInfo);

  public abstract Func<T, object> CreateGet<T>(FieldInfo fieldInfo);

  public abstract Action<T, object> CreateSet<T>(FieldInfo fieldInfo);

  public abstract Action<T, object> CreateSet<T>(PropertyInfo propertyInfo);
}
