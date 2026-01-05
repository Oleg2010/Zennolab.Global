// Decompiled with JetBrains decompiler
// Type: Global.ZennoExtensions.GlobalExtensions
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using ZennoLab.InterfacesLibrary.Enums.Parser;

#nullable disable
namespace Global.ZennoExtensions;

public static class GlobalExtensions
{
  public static IEnumerable<T> Shuffle<T>(this IEnumerable<T> source)
  {
    Random rand = new Random(Variables.MainRandom.GetNext(int.MaxValue));
    return (IEnumerable<T>) source.Select<T, Tuple<int, object>>((Func<T, Tuple<int, object>>) (t => new Tuple<int, object>(rand.Next(), (object) t))).OrderBy<Tuple<int, object>, int>((Func<Tuple<int, object>, int>) (pair => pair.Item1)).Select<Tuple<int, object>, T>((Func<Tuple<int, object>, T>) (pair => (T) pair.Item2)).ToList<T>();
  }

  public static void Shuffle<T>(this List<T> source)
  {
    Random rand = new Random(Variables.MainRandom.GetNext(int.MaxValue));
    List<T> list = source.Select<T, Tuple<int, object>>((Func<T, Tuple<int, object>>) (t => new Tuple<int, object>(rand.Next(), (object) t))).OrderBy<Tuple<int, object>, int>((Func<Tuple<int, object>, int>) (pair => pair.Item1)).Select<Tuple<int, object>, T>((Func<Tuple<int, object>, T>) (pair => (T) pair.Item2)).ToList<T>();
    for (int index = 0; index < source.Count; ++index)
      source[index] = list[index];
  }

  public static IEnumerable<T> Range<T>(this IEnumerable<T> source, string range)
  {
    return ((IEnumerable<int>) ElementsFromCollection.NumbersOfElementCollection(source.Count<T>(), range)).Select<int, T>(new Func<int, T>(((Enumerable) source).ElementAt<T>));
  }

  public static void Range<T>(this List<T> source, string range)
  {
    int[] indexes = ElementsFromCollection.NumbersOfElementCollection(source.Count, range);
    foreach (T obj in source.Where<T>((Func<T, int, bool>) ((arg1, i) => !((IEnumerable<int>) indexes).Contains<int>(i))).ToList<T>())
      source.Remove(obj);
  }

  public static IEnumerable<string> Filter(
    this IEnumerable<string> source,
    FilterType filterType,
    string filter)
  {
    IEnumerable<string> strings;
    switch (filterType)
    {
      case FilterType.Contains:
        strings = source.Where<string>((Func<string, bool>) (t => t.Contains(filter)));
        break;
      case FilterType.NotContains:
        strings = source.Where<string>((Func<string, bool>) (t => !t.Contains(filter)));
        break;
      case FilterType.Regex:
        Regex regex = new Regex(filter);
        strings = source.Where<string>((Func<string, bool>) (t => regex.IsMatch(t)));
        break;
      default:
        strings = (IEnumerable<string>) source.ToList<string>();
        break;
    }
    return strings;
  }

  public static void Filter(this List<string> source, FilterType filterType, string filter)
  {
    switch (filterType)
    {
      case FilterType.Contains:
        source.RemoveAll((Predicate<string>) (t => !t.Contains(filter)));
        break;
      case FilterType.NotContains:
        source.RemoveAll((Predicate<string>) (t => t.Contains(filter)));
        break;
      case FilterType.Regex:
        Regex regex = new Regex(filter);
        source.RemoveAll((Predicate<string>) (t => !regex.IsMatch(t)));
        break;
    }
  }

  public static string GetMD5Hash(this string source)
  {
    using (MD5CryptoServiceProvider cryptoServiceProvider = new MD5CryptoServiceProvider())
    {
      byte[] bytes = Encoding.ASCII.GetBytes(source);
      byte[] hash = cryptoServiceProvider.ComputeHash(bytes);
      string empty = string.Empty;
      for (int index = 0; index < hash.Length; ++index)
        empty += hash[index].ToString("x2").ToLower();
      return empty;
    }
  }

  public static string RemoveCSharpComments(this string source)
  {
    int length = source.Length;
    StringBuilder stringBuilder = new StringBuilder(length);
    int num1 = -1;
    int num2 = 0;
    for (int index = 0; index < length; ++index)
    {
      char ch = source[index];
      char? nullable1;
      char? nullable2;
      if (index + 1 >= length)
      {
        nullable1 = new char?();
        nullable2 = nullable1;
      }
      else
        nullable2 = new char?(source[index + 1]);
      char? nullable3 = nullable2;
      char? nullable4;
      if (index + 2 >= length)
      {
        nullable1 = new char?();
        nullable4 = nullable1;
      }
      else
        nullable4 = new char?(source[index + 2]);
      char? nullable5 = nullable4;
      char? nullable6;
      if (index - 1 <= 0)
      {
        nullable1 = new char?();
        nullable6 = nullable1;
      }
      else
        nullable6 = new char?(source[index - 1]);
      char? nullable7 = nullable6;
      int? nullable8;
      switch (num1)
      {
        case -1:
          if (ch == '/')
          {
            nullable1 = nullable3;
            nullable8 = nullable1.HasValue ? new int?((int) nullable1.GetValueOrDefault()) : new int?();
            int num3 = 42;
            if (nullable8.GetValueOrDefault() == num3 & nullable8.HasValue)
            {
              num2 = index;
              num1 = 0;
              ++index;
              break;
            }
          }
          if (ch == '/')
          {
            nullable1 = nullable3;
            nullable8 = nullable1.HasValue ? new int?((int) nullable1.GetValueOrDefault()) : new int?();
            int num4 = 47;
            if (nullable8.GetValueOrDefault() == num4 & nullable8.HasValue)
            {
              num1 = 1;
              ++index;
              break;
            }
          }
          if (ch == '"')
          {
            num1 = 2;
            stringBuilder.Append(ch);
            break;
          }
          if (ch == '@')
          {
            nullable1 = nullable3;
            nullable8 = nullable1.HasValue ? new int?((int) nullable1.GetValueOrDefault()) : new int?();
            int num5 = 34;
            if (nullable8.GetValueOrDefault() == num5 & nullable8.HasValue)
            {
              num1 = 3;
              stringBuilder.Append(ch);
              stringBuilder.Append(nullable3.Value);
              ++index;
              break;
            }
          }
          if (ch == '@')
          {
            nullable1 = nullable3;
            nullable8 = nullable1.HasValue ? new int?((int) nullable1.GetValueOrDefault()) : new int?();
            int num6 = 36;
            if (nullable8.GetValueOrDefault() == num6 & nullable8.HasValue)
            {
              nullable1 = nullable5;
              nullable8 = nullable1.HasValue ? new int?((int) nullable1.GetValueOrDefault()) : new int?();
              int num7 = 34;
              if (nullable8.GetValueOrDefault() == num7 & nullable8.HasValue)
              {
                num1 = 3;
                stringBuilder.Append(ch);
                stringBuilder.Append(nullable3.Value);
                stringBuilder.Append(nullable5.Value);
                index += 2;
                break;
              }
            }
          }
          stringBuilder.Append(ch);
          break;
        case 0:
          if (ch == '*')
          {
            nullable1 = nullable3;
            nullable8 = nullable1.HasValue ? new int?((int) nullable1.GetValueOrDefault()) : new int?();
            int num8 = 47;
            if (nullable8.GetValueOrDefault() == num8 & nullable8.HasValue)
            {
              stringBuilder.Append(' ');
              num1 = -1;
              ++index;
              break;
            }
            break;
          }
          break;
        case 1:
          if (ch == '\n')
          {
            stringBuilder.Append(ch);
            num1 = -1;
            break;
          }
          break;
        case 2:
          stringBuilder.Append(ch);
          nullable1 = nullable7;
          nullable8 = nullable1.HasValue ? new int?((int) nullable1.GetValueOrDefault()) : new int?();
          int num9 = 92;
          if (!(nullable8.GetValueOrDefault() == num9 & nullable8.HasValue) && ch == '"' || ch == '\n')
          {
            num1 = -1;
            break;
          }
          break;
        case 3:
          stringBuilder.Append(ch);
          if (ch == '"')
          {
            nullable1 = nullable3;
            nullable8 = nullable1.HasValue ? new int?((int) nullable1.GetValueOrDefault()) : new int?();
            int num10 = 34;
            if (nullable8.GetValueOrDefault() == num10 & nullable8.HasValue)
            {
              stringBuilder.Append((object) nullable3);
              ++index;
              break;
            }
            num1 = -1;
            break;
          }
          break;
      }
    }
    if (num1 == 0)
    {
      for (int index = num2; index < length; ++index)
        stringBuilder.Append(source[index]);
    }
    return stringBuilder.ToString();
  }

  public static bool CheckUri(this string url)
  {
    try
    {
      UriBuilder uriBuilder = new UriBuilder(url);
      return true;
    }
    catch
    {
      return false;
    }
  }

  public static bool IsUriHttpOrHttps(this string url)
  {
    try
    {
      UriBuilder uriBuilder = new UriBuilder(url);
      return string.Equals(uriBuilder.Scheme, "https", StringComparison.InvariantCultureIgnoreCase) || string.Equals(uriBuilder.Scheme, "http", StringComparison.InvariantCultureIgnoreCase);
    }
    catch
    {
      return false;
    }
  }

  public static string NormalizeUrl(this string url)
  {
    try
    {
      UriBuilder uriBuilder = new UriBuilder(url);
      if (uriBuilder.Uri.HostNameType != UriHostNameType.Unknown)
        return uriBuilder.Uri.AbsoluteUri;
      return url.Equals("about:blank", StringComparison.OrdinalIgnoreCase) ? url : "http://" + url;
    }
    catch
    {
      return (string) null;
    }
  }

  public static bool CheckSubDomain(this string url, string domain)
  {
    try
    {
      string[] strArray1 = url.Split(new string[1]{ "." }, StringSplitOptions.RemoveEmptyEntries);
      string[] strArray2 = domain.Split(new string[1]{ "." }, StringSplitOptions.RemoveEmptyEntries);
      if (strArray2.Length > strArray1.Length)
        return false;
      int num = strArray1.Length - strArray2.Length;
      for (int index = strArray2.Length - 1; index >= 0; --index)
      {
        if (!strArray2[index].Equals(strArray1[index + num], StringComparison.OrdinalIgnoreCase))
          return false;
      }
      return true;
    }
    catch
    {
      return false;
    }
  }

  public static string Truncate(this string value, int maxLength, bool addDots = false)
  {
    if (string.IsNullOrEmpty(value))
      return value;
    return addDots ? (value.Length > maxLength + 3 ? value.Substring(0, maxLength) + "..." : value) : (value.Length > maxLength ? value.Substring(0, maxLength) : value);
  }

  public static string GetDescription(this Enum value)
  {
    string name = string.Empty;
    if (value != null)
    {
      name = value.ToString();
      object[] customAttributes = value.GetType().GetField(name).GetCustomAttributes(typeof (DescriptionAttribute), false);
      if (customAttributes.Length != 0)
        name = (customAttributes[0] as DescriptionAttribute).Description;
    }
    return name;
  }
}
