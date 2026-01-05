// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Utilities.DynamicProxy`1
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Collections.Generic;
using System.Dynamic;

#nullable disable
namespace Global.ZennoLab.Json.Utilities;

internal class DynamicProxy<T>
{
  public virtual IEnumerable<string> GetDynamicMemberNames(T instance)
  {
    return (IEnumerable<string>) new string[0];
  }

  public virtual bool TryBinaryOperation(
    T instance,
    BinaryOperationBinder binder,
    object arg,
    out object result)
  {
    result = (object) null;
    return false;
  }

  public virtual bool TryConvert(T instance, ConvertBinder binder, out object result)
  {
    result = (object) null;
    return false;
  }

  public virtual bool TryCreateInstance(
    T instance,
    CreateInstanceBinder binder,
    object[] args,
    out object result)
  {
    result = (object) null;
    return false;
  }

  public virtual bool TryDeleteIndex(T instance, DeleteIndexBinder binder, object[] indexes)
  {
    return false;
  }

  public virtual bool TryDeleteMember(T instance, DeleteMemberBinder binder) => false;

  public virtual bool TryGetIndex(
    T instance,
    GetIndexBinder binder,
    object[] indexes,
    out object result)
  {
    result = (object) null;
    return false;
  }

  public virtual bool TryGetMember(T instance, GetMemberBinder binder, out object result)
  {
    result = (object) null;
    return false;
  }

  public virtual bool TryInvoke(T instance, InvokeBinder binder, object[] args, out object result)
  {
    result = (object) null;
    return false;
  }

  public virtual bool TryInvokeMember(
    T instance,
    InvokeMemberBinder binder,
    object[] args,
    out object result)
  {
    result = (object) null;
    return false;
  }

  public virtual bool TrySetIndex(
    T instance,
    SetIndexBinder binder,
    object[] indexes,
    object value)
  {
    return false;
  }

  public virtual bool TrySetMember(T instance, SetMemberBinder binder, object value) => false;

  public virtual bool TryUnaryOperation(T instance, UnaryOperationBinder binder, out object result)
  {
    result = (object) null;
    return false;
  }
}
