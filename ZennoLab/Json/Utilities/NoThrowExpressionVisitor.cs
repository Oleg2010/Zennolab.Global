// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Utilities.NoThrowExpressionVisitor
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Linq.Expressions;

#nullable disable
namespace Global.ZennoLab.Json.Utilities;

internal class NoThrowExpressionVisitor : ExpressionVisitor
{
  internal static readonly object ErrorResult = new object();

  protected override Expression VisitConditional(ConditionalExpression node)
  {
    return node.IfFalse.NodeType == ExpressionType.Throw ? (Expression) Expression.Condition(node.Test, node.IfTrue, (Expression) Expression.Constant(NoThrowExpressionVisitor.ErrorResult)) : base.VisitConditional(node);
  }
}
