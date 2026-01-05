// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Utilities.NoThrowSetBinderMember
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Dynamic;

#nullable disable
namespace Global.ZennoLab.Json.Utilities;

internal class NoThrowSetBinderMember : SetMemberBinder
{
  private readonly SetMemberBinder _innerBinder;

  public NoThrowSetBinderMember(SetMemberBinder innerBinder)
    : base(innerBinder.Name, innerBinder.IgnoreCase)
  {
    this._innerBinder = innerBinder;
  }

  public override DynamicMetaObject FallbackSetMember(
    DynamicMetaObject target,
    DynamicMetaObject value,
    DynamicMetaObject errorSuggestion)
  {
    DynamicMetaObject dynamicMetaObject = this._innerBinder.Bind(target, new DynamicMetaObject[1]
    {
      value
    });
    return new DynamicMetaObject(new NoThrowExpressionVisitor().Visit(dynamicMetaObject.Expression), dynamicMetaObject.Restrictions);
  }
}
