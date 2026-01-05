// Decompiled with JetBrains decompiler
// Type: Global.Helpers.HtmlTagFilter
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

#nullable disable
namespace Global.Helpers;

public class HtmlTagFilter
{
  private const string FLAG = "_!d4Rt)-1Nu";
  public static string[] DefaultTags = new string[16 /*0x10*/]
  {
    "input",
    "select",
    "multiselect",
    "textarea",
    "body",
    "form",
    "a",
    "img",
    "button",
    "div",
    "label",
    "font",
    "frame",
    "iframe",
    "span",
    "p"
  };
  private static string[] _notBorderTags = new string[6]
  {
    "input",
    "img",
    "frame",
    "link",
    "meta",
    "param"
  };
  private string[] _tags;
  private char[] _opers = new char[1]{ '<' };
  private char[] _ends = new char[2]{ ' ', '>' };

  public string TagFilter(string filter, string source)
  {
    this._tags = ((IEnumerable<string>) filter.ToLower().Split(';')).Select<string, string>((Func<string, string>) (s => s.Trim())).ToArray<string>();
    StringBuilder stringBuilder = new StringBuilder();
    int index = 0;
    int num = 0;
    while (index < source.Length)
    {
      if (((IEnumerable<char>) this._opers).Contains<char>(char.ToLower(source[index])))
      {
        string str = this.Tagers(source, ref index);
        switch (str)
        {
          case null:
            continue;
          case "_!d4Rt)-1Nu":
            str = source.Substring(num + 1, index - num);
            stringBuilder.Remove(stringBuilder.Length - Environment.NewLine.Length, Environment.NewLine.Length);
            break;
        }
        num = index;
        stringBuilder.AppendLine(str);
      }
      else
        ++index;
    }
    return stringBuilder.ToString();
  }

  private string Tagers(string input, ref int index)
  {
    string tag1 = this.GetTag(input, ref index);
    if (!((IEnumerable<string>) this._tags).Contains<string>(tag1.ToLower()))
      return tag1.StartsWith("/", StringComparison.OrdinalIgnoreCase) && ((IEnumerable<string>) this._tags).Contains<string>(tag1.Substring(1).ToLower()) && ((IEnumerable<string>) HtmlTagFilter._notBorderTags).Contains<string>(tag1.Substring(1).ToLower()) ? "_!d4Rt)-1Nu" : (string) null;
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.Append('<');
    stringBuilder.Append(tag1);
    int num = 1;
    while (num != 0 && index < input.Length)
    {
      if (((IEnumerable<char>) this._opers).Contains<char>(char.ToLower(input[index])))
      {
        stringBuilder.Append(input[index]);
        string tag2 = this.GetTag(input, ref index);
        stringBuilder.Append(tag2);
        if (tag2.Equals(tag1, StringComparison.OrdinalIgnoreCase))
          ++num;
        else if (tag2.StartsWith("/") && tag2.Equals("/" + tag1, StringComparison.OrdinalIgnoreCase))
          --num;
      }
      else if (((IEnumerable<string>) HtmlTagFilter._notBorderTags).Contains<string>(tag1.ToLower()) && input[index] == '>')
        num = 0;
      else
        stringBuilder.Append(input[index++]);
    }
    if (num == 0)
      stringBuilder.Append(">");
    return stringBuilder.ToString();
  }

  private string GetTag(string input, ref int index)
  {
    StringBuilder stringBuilder = new StringBuilder();
    if (((IEnumerable<char>) this._opers).Contains<char>(char.ToLower(input[index])))
      ++index;
    while (index < input.Length && input[index] == ' ')
      ++index;
    while (index < input.Length && !((IEnumerable<char>) this._ends).Contains<char>(char.ToLower(input[index])))
    {
      stringBuilder.Append(input[index]);
      ++index;
    }
    return stringBuilder.ToString();
  }
}
