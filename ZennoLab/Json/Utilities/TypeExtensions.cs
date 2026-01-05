// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Utilities.TypeExtensions
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Reflection;

#nullable disable
namespace Global.ZennoLab.Json.Utilities;

internal static class TypeExtensions
{
  public static MethodInfo Method(this Delegate d) => d.Method;

  public static MemberTypes MemberType(this MemberInfo memberInfo) => memberInfo.MemberType;

  public static bool ContainsGenericParameters(this Type type) => type.ContainsGenericParameters;

  public static bool IsInterface(this Type type) => type.IsInterface;

  public static bool IsGenericType(this Type type) => type.IsGenericType;

  public static bool IsGenericTypeDefinition(this Type type) => type.IsGenericTypeDefinition;

  public static Type BaseType(this Type type) => type.BaseType;

  public static System.Reflection.Assembly Assembly(this Type type) => type.Assembly;

  public static bool IsEnum(this Type type) => type.IsEnum;

  public static bool IsClass(this Type type) => type.IsClass;

  public static bool IsSealed(this Type type) => type.IsSealed;

  public static bool IsAbstract(this Type type) => type.IsAbstract;

  public static bool IsVisible(this Type type) => type.IsVisible;

  public static bool IsValueType(this Type type) => type.IsValueType;

  public static bool AssignableToTypeName(this Type type, string fullTypeName, out Type match)
  {
    for (Type type1 = type; type1 != (Type) null; type1 = type1.BaseType())
    {
      if (string.Equals(type1.FullName, fullTypeName, StringComparison.Ordinal))
      {
        match = type1;
        return true;
      }
    }
    foreach (MemberInfo memberInfo in type.GetInterfaces())
    {
      if (string.Equals(memberInfo.Name, fullTypeName, StringComparison.Ordinal))
      {
        match = type;
        return true;
      }
    }
    match = (Type) null;
    return false;
  }

  public static bool AssignableToTypeName(this Type type, string fullTypeName)
  {
    return type.AssignableToTypeName(fullTypeName, out Type _);
  }

  public static bool ImplementInterface(this Type type, Type interfaceType)
  {
    for (Type type1 = type; type1 != (Type) null; type1 = type1.BaseType())
    {
      foreach (Type type2 in (IEnumerable<Type>) type1.GetInterfaces())
      {
        if (type2 == interfaceType || type2 != (Type) null && type2.ImplementInterface(interfaceType))
          return true;
      }
    }
    return false;
  }
}
