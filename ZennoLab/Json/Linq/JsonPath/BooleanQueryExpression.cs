// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Linq.JsonPath.BooleanQueryExpression
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Utilities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

#nullable disable
namespace Global.ZennoLab.Json.Linq.JsonPath;

internal class BooleanQueryExpression : QueryExpression
{
  public List<PathFilter> Path { get; set; }

  public JValue Value { get; set; }

  public override bool IsMatch(JToken t)
  {
    foreach (JToken jtoken in JPath.Evaluate(this.Path, t, false))
    {
      JValue jvalue = jtoken as JValue;
      switch (this.Operator)
      {
        case QueryOperator.Equals:
          if (jvalue != null && this.EqualsWithStringCoercion(jvalue, this.Value))
            return true;
          continue;
        case QueryOperator.NotEquals:
          if (jvalue != null && !this.EqualsWithStringCoercion(jvalue, this.Value))
            return true;
          continue;
        case QueryOperator.Exists:
          return true;
        case QueryOperator.LessThan:
          if (jvalue != null && jvalue.CompareTo(this.Value) < 0)
            return true;
          continue;
        case QueryOperator.LessThanOrEquals:
          if (jvalue != null && jvalue.CompareTo(this.Value) <= 0)
            return true;
          continue;
        case QueryOperator.GreaterThan:
          if (jvalue != null && jvalue.CompareTo(this.Value) > 0)
            return true;
          continue;
        case QueryOperator.GreaterThanOrEquals:
          if (jvalue != null && jvalue.CompareTo(this.Value) >= 0)
            return true;
          continue;
        default:
          throw new ArgumentOutOfRangeException();
      }
    }
    return false;
  }

  private bool EqualsWithStringCoercion(JValue value, JValue queryValue)
  {
    if (value.Equals(queryValue))
      return true;
    if (queryValue.Type != JTokenType.String)
      return false;
    string b = (string) queryValue.Value;
    string a;
    switch (value.Type)
    {
      case JTokenType.Date:
        using (StringWriter stringWriter = StringUtils.CreateStringWriter(64 /*0x40*/))
        {
          if (value.Value is DateTimeOffset dateTimeOffset)
            DateTimeUtils.WriteDateTimeOffsetString((TextWriter) stringWriter, dateTimeOffset, DateFormatHandling.IsoDateFormat, (string) null, CultureInfo.InvariantCulture);
          else
            DateTimeUtils.WriteDateTimeString((TextWriter) stringWriter, (DateTime) value.Value, DateFormatHandling.IsoDateFormat, (string) null, CultureInfo.InvariantCulture);
          a = stringWriter.ToString();
          break;
        }
      case JTokenType.Bytes:
        a = Convert.ToBase64String((byte[]) value.Value);
        break;
      case JTokenType.Guid:
      case JTokenType.TimeSpan:
        a = value.Value.ToString();
        break;
      case JTokenType.Uri:
        a = ((Uri) value.Value).OriginalString;
        break;
      default:
        return false;
    }
    return string.Equals(a, b, StringComparison.Ordinal);
  }
}
