// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Utilities.ReflectionObject
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Reflection;

#nullable disable
namespace Global.ZennoLab.Json.Utilities;

internal class ReflectionObject
{
  public ObjectConstructor<object> Creator { get; private set; }

  public IDictionary<string, ReflectionMember> Members { get; private set; }

  public ReflectionObject()
  {
    this.Members = (IDictionary<string, ReflectionMember>) new Dictionary<string, ReflectionMember>();
  }

  public object GetValue(object target, string member) => this.Members[member].Getter(target);

  public void SetValue(object target, string member, object value)
  {
    this.Members[member].Setter(target, value);
  }

  public Type GetType(string member) => this.Members[member].MemberType;

  public static ReflectionObject Create(Type t, params string[] memberNames)
  {
    return ReflectionObject.Create(t, (MethodBase) null, memberNames);
  }

  public static ReflectionObject Create(Type t, MethodBase creator, params string[] memberNames)
  {
    ReflectionObject reflectionObject = new ReflectionObject();
    ReflectionDelegateFactory reflectionDelegateFactory = JsonTypeReflector.ReflectionDelegateFactory;
    if (creator != (MethodBase) null)
      reflectionObject.Creator = reflectionDelegateFactory.CreateParameterizedConstructor(creator);
    else if (ReflectionUtils.HasDefaultConstructor(t, false))
    {
      Func<object> ctor = reflectionDelegateFactory.CreateDefaultConstructor<object>(t);
      reflectionObject.Creator = (ObjectConstructor<object>) (args => ctor());
    }
    foreach (string memberName in memberNames)
    {
      MemberInfo[] member = t.GetMember(memberName, BindingFlags.Instance | BindingFlags.Public);
      MemberInfo memberInfo = member.Length == 1 ? ((IEnumerable<MemberInfo>) member).Single<MemberInfo>() : throw new ArgumentException("Expected a single member with the name '{0}'.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) memberName));
      ReflectionMember reflectionMember = new ReflectionMember();
      switch (memberInfo.MemberType())
      {
        case MemberTypes.Field:
        case MemberTypes.Property:
          if (ReflectionUtils.CanReadMemberValue(memberInfo, false))
            reflectionMember.Getter = reflectionDelegateFactory.CreateGet<object>(memberInfo);
          if (ReflectionUtils.CanSetMemberValue(memberInfo, false, false))
          {
            reflectionMember.Setter = reflectionDelegateFactory.CreateSet<object>(memberInfo);
            break;
          }
          break;
        case MemberTypes.Method:
          MethodInfo method = (MethodInfo) memberInfo;
          if (method.IsPublic)
          {
            ParameterInfo[] parameters = method.GetParameters();
            if (parameters.Length == 0 && method.ReturnType != typeof (void))
            {
              MethodCall<object, object> call = reflectionDelegateFactory.CreateMethodCall<object>((MethodBase) method);
              reflectionMember.Getter = (Func<object, object>) (target => call(target));
              break;
            }
            if (parameters.Length == 1 && method.ReturnType == typeof (void))
            {
              MethodCall<object, object> call = reflectionDelegateFactory.CreateMethodCall<object>((MethodBase) method);
              object obj;
              reflectionMember.Setter = (Action<object, object>) ((target, arg) => obj = call(target, arg));
              break;
            }
            break;
          }
          break;
        default:
          throw new ArgumentException("Unexpected member type '{0}' for member '{1}'.".FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) memberInfo.MemberType(), (object) memberInfo.Name));
      }
      if (ReflectionUtils.CanReadMemberValue(memberInfo, false))
        reflectionMember.Getter = reflectionDelegateFactory.CreateGet<object>(memberInfo);
      if (ReflectionUtils.CanSetMemberValue(memberInfo, false, false))
        reflectionMember.Setter = reflectionDelegateFactory.CreateSet<object>(memberInfo);
      reflectionMember.MemberType = ReflectionUtils.GetMemberUnderlyingType(memberInfo);
      reflectionObject.Members[memberName] = reflectionMember;
    }
    return reflectionObject;
  }
}
