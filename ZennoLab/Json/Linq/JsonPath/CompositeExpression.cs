// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Linq.JsonPath.CompositeExpression
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Global.ZennoLab.Json.Linq.JsonPath;

internal class CompositeExpression : QueryExpression
{
  public List<QueryExpression> Expressions { get; set; }

  public CompositeExpression() => this.Expressions = new List<QueryExpression>();

  public override bool IsMatch(JToken t)
  {
    switch (this.Operator)
    {
      case QueryOperator.And:
        foreach (QueryExpression expression in this.Expressions)
        {
          if (!expression.IsMatch(t))
            return false;
        }
        return true;
      case QueryOperator.Or:
        foreach (QueryExpression expression in this.Expressions)
        {
          if (expression.IsMatch(t))
            return true;
        }
        return false;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }
}
