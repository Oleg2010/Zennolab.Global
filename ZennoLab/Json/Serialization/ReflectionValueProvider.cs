// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Serialization.ReflectionValueProvider
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Utilities;
using System;
using System.Globalization;
using System.Reflection;

#nullable disable
namespace Global.ZennoLab.Json.Serialization;

public class ReflectionValueProvider : IValueProvider
{
  private readonly MemberInfo _memberInfo;

  public ReflectionValueProvider(MemberInfo memberInfo)
  {
    ValidationUtils.ArgumentNotNull((object) memberInfo, nameof (memberInfo));
    this._memberInfo = memberInfo;
  }

  public void SetValue(object target, object value)
  {
    try
    {
      ReflectionUtils.SetMemberValue(this._memberInfo, target, value);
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
      return ReflectionUtils.GetMemberValue(this._memberInfo, target);
    }
    catch (Exception ex)
    {
      throw new JsonSerializationException("Error getting value from '{0}' on '{1}'.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) this._memberInfo.Name, (object) target.GetType()), ex);
    }
  }
}
