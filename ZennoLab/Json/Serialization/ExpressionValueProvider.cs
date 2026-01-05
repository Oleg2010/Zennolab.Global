// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Serialization.ExpressionValueProvider
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Utilities;
using System;
using System.Globalization;
using System.Reflection;

#nullable disable
namespace Global.ZennoLab.Json.Serialization;

public class ExpressionValueProvider : IValueProvider
{
  private readonly MemberInfo _memberInfo;
  private Func<object, object> _getter;
  private Action<object, object> _setter;

  public ExpressionValueProvider(MemberInfo memberInfo)
  {
    ValidationUtils.ArgumentNotNull((object) memberInfo, nameof (memberInfo));
    this._memberInfo = memberInfo;
  }

  public void SetValue(object target, object value)
  {
    try
    {
      if (this._setter == null)
        this._setter = ExpressionReflectionDelegateFactory.Instance.CreateSet<object>(this._memberInfo);
      this._setter(target, value);
    }
    catch (Exception ex)
    {
      throw new JsonSerializationException("Error setting value to '{0}' on '{1}'.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) this._memberInfo.Name, (object) target.GetType()), ex);
    }
  }

  public object GetValue(object target)
  {
    try
    {
      if (this._getter == null)
        this._getter = ExpressionReflectionDelegateFactory.Instance.CreateGet<object>(this._memberInfo);
      return this._getter(target);
    }
    catch (Exception ex)
    {
      throw new JsonSerializationException("Error getting value from '{0}' on '{1}'.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) this._memberInfo.Name, (object) target.GetType()), ex);
    }
  }
}
