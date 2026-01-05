// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Utilities.NoThrowGetBinderMember
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Dynamic;

#nullable disable
namespace Global.ZennoLab.Json.Utilities;

internal class NoThrowGetBinderMember : GetMemberBinder
{
  private readonly GetMemberBinder _innerBinder;

  public NoThrowGetBinderMember(GetMemberBinder innerBinder)
    : base(innerBinder.Name, innerBinder.IgnoreCase)
  {
    this._innerBinder = innerBinder;
  }

  public override DynamicMetaObject FallbackGetMember(
    DynamicMetaObject target,
    DynamicMetaObject errorSuggestion)
  {
    DynamicMetaObject dynamicMetaObject = this._innerBinder.Bind(target, new DynamicMetaObject[0]);
    return new DynamicMetaObject(new NoThrowExpressionVisitor().Visit(dynamicMetaObject.Expression), dynamicMetaObject.Restrictions);
  }
}
