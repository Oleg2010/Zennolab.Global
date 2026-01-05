// Decompiled with JetBrains decompiler
// Type: Global.ElementsFromCollection
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.SpecialClass;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

#nullable disable
namespace Global;

public class ElementsFromCollection
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  private const string STR_ALL = "all";
  private const string STR_END = "end";
  private const string STR_LAST = "last";

  public static int[] NumbersOfElementCollection(
    int elementsInCollection,
    string path,
    bool upperBoundAchieved = false)
  {
    return ElementsFromCollection.Parse(elementsInCollection, path, upperBoundAchieved);
  }

  private static List<string> GeneratePoliz(string path, out bool success)
  {
    string[] source1 = new string[6]
    {
      "random",
      "odd",
      "even",
      "randomall",
      "oddall",
      "evenall"
    };
    string[] source2 = new string[1]{ "-" };
    string[] source3 = new string[2]{ ",", ";" };
    success = true;
    Stack<string> source4 = new Stack<string>();
    List<string> poliz = new List<string>();
    StringBuilder stringBuilder = new StringBuilder();
    int index = 0;
    char ch = path[index];
    while (index < path.Length)
    {
      char c = path[index];
      if (c == ' ')
        ++index;
      else if (char.IsLetter(c))
      {
        for (; char.IsLetter(c); c = path[index])
        {
          stringBuilder.Append(c);
          ++index;
          if (index >= path.Length)
            break;
        }
        string str1 = stringBuilder.ToString();
        stringBuilder.Clear();
        if (((IEnumerable<string>) source2).Contains<string>(str1))
          source4.Push(str1);
        else if (((IEnumerable<string>) source1).Contains<string>(str1))
        {
          stringBuilder.Append(str1);
          if (char.IsDigit(c))
          {
            for (; char.IsDigit(c); c = path[index])
            {
              stringBuilder.Append(c);
              ++index;
              if (index >= path.Length)
                break;
            }
          }
          string str2 = stringBuilder.ToString();
          stringBuilder.Clear();
          source4.Push(str2);
        }
        else
          poliz.Add(str1);
      }
      else if (char.IsDigit(c))
      {
        for (; char.IsDigit(c); c = path[index])
        {
          stringBuilder.Append(c);
          ++index;
          if (index >= path.Length)
            break;
        }
        string str = stringBuilder.ToString();
        stringBuilder.Clear();
        poliz.Add(str);
      }
      else
      {
        switch (c)
        {
          case '(':
            source4.Push("(");
            ++index;
            continue;
          case ')':
            if (!source4.Any<string>())
              throw new Exception("Parsing error (expected operator '('): " + path);
            string op;
            for (op = source4.Pop(); !op.Equals("("); op = source4.Pop())
            {
              poliz.Add(op);
              if (!source4.Any<string>())
                throw new Exception("Parsing error (expected operator '(')" + path);
            }
            op = source4.Peek();
            if (((IEnumerable<string>) source1).Any<string>((Func<string, bool>) (v => op.StartsWith(v))))
            {
              poliz.Add(op);
              source4.Pop();
            }
            ++index;
            continue;
          default:
            if (((IEnumerable<string>) source2).Contains<string>(c.ToString()))
            {
              while (source4.Any<string>() && ((IEnumerable<string>) source2).Contains<string>(source4.Peek()))
                poliz.Add(source4.Pop());
              source4.Push(c.ToString());
              ++index;
              continue;
            }
            if (((IEnumerable<string>) source3).Contains<string>(c.ToString()))
            {
              while (source4.Any<string>())
              {
                if (((IEnumerable<string>) source2).Contains<string>(source4.Peek()))
                  poliz.Add(source4.Pop());
                else if (((IEnumerable<string>) source3).Contains<string>(source4.Peek()))
                  poliz.Add(source4.Pop());
                else
                  break;
              }
              source4.Push(c.ToString());
              ++index;
              continue;
            }
            success = false;
            return poliz;
        }
      }
    }
    while (source4.Any<string>())
      poliz.Add(source4.Pop());
    return poliz;
  }

  private static int[] Parse(int elementsInCollection, string path, bool upperBoundAchieved = false)
  {
    Random random = new Random(StaticRandom.Value.Next());
    int maxElements = Math.Max(0, elementsInCollection - 1);
    int[] numArray1 = (int[]) null;
    path = path.ToLower();
    if (upperBoundAchieved && (path == "end" || path == "last"))
      return new int[1]{ elementsInCollection };
    if (elementsInCollection == 0)
      return path == "end" || path == "last" || path == "0" ? new int[1] : new int[0];
    if (path == "random")
      path = $"random1({"all"})";
    if (path == "odd")
      path = $"odd1({"all"})";
    if (path == "even")
      path = $"even1({"all"})";
    bool success;
    List<string> poliz = ElementsFromCollection.GeneratePoliz(path, out success);
    if (!success)
      return new int[0];
    try
    {
      Stack<int[]> source1 = new Stack<int[]>();
      Stack<string> stringStack = new Stack<string>();
      for (int index1 = 0; index1 < poliz.Count; ++index1)
      {
        if (poliz[index1] == "-")
        {
          string s1 = stringStack.Pop();
          string s2 = stringStack.Pop();
          source1.Pop();
          source1.Pop();
          if (s2 == "end" || s2 == "last")
          {
            int result;
            if (!int.TryParse(s1, out result))
              throw new Exception($"Invalid format of the collection numbers: {s2}-{s1}");
            result = maxElements - result;
            if (result < 0)
              result = 0;
            if (result > maxElements)
              result = maxElements;
            stringStack.Push(result.ToString());
            source1.Push(new int[1]{ result });
          }
          else if (s1 == "end" || s1 == "last")
          {
            int val1 = int.Parse(s2);
            int val2 = maxElements;
            stringStack.Push("range");
            int start = Math.Min(val1, val2);
            int count = val2 - val1 + 1;
            if (maxElements - count - start + 1 < 0)
              count += maxElements - count - start + 1;
            source1.Push(count > 0 ? Enumerable.Range(start, count).ToArray<int>() : new int[0]);
          }
          else
          {
            int val1 = int.Parse(s2);
            int val2 = int.Parse(s1);
            stringStack.Push("range");
            int start = Math.Min(val1, val2);
            int count = val2 - val1 + 1;
            if (maxElements - count - start + 1 < 0)
              count += maxElements - count - start + 1;
            source1.Push(count > 0 ? Enumerable.Range(start, count).ToArray<int>() : new int[0]);
          }
        }
        else if (poliz[index1] == "," || poliz[index1] == ";")
        {
          stringStack.Pop();
          stringStack.Pop();
          int[] numArray2 = source1.Pop();
          int[] collection = source1.Pop();
          stringStack.Push("union");
          List<int> source2 = new List<int>((IEnumerable<int>) collection);
          foreach (int num in numArray2)
          {
            if (!source2.Contains(num))
              source2.Add(num);
          }
          if (source2.Any<int>((Func<int, bool>) (s => s > maxElements)))
            source1.Push(new int[0]);
          else
            source1.Push(source2.ToArray());
        }
        else if (poliz[index1].StartsWith("random"))
        {
          List<int> intList1 = new List<int>();
          if (source1.Any<int[]>())
          {
            stringStack.Pop();
            intList1.AddRange((IEnumerable<int>) source1.Pop());
          }
          else
            intList1.AddRange(Enumerable.Range(0, maxElements + 1));
          int result;
          if (!int.TryParse(poliz[index1].Remove(0, 6), out result))
            result = poliz[index1].EndsWith("all") ? intList1.Count : 1;
          List<int> intList2 = new List<int>();
          for (int index2 = 0; index2 < result && intList1.Count > 0; ++index2)
          {
            int index3 = random.Next(intList1.Count);
            intList2.Add(intList1[index3]);
            intList1.RemoveAt(index3);
          }
          stringStack.Push("rnd");
          source1.Push(intList2.ToArray());
        }
        else if (poliz[index1].StartsWith("odd"))
        {
          List<int> intList3 = new List<int>();
          if (source1.Any<int[]>())
          {
            stringStack.Pop();
            intList3.AddRange((IEnumerable<int>) source1.Pop());
          }
          else
            intList3.AddRange(Enumerable.Range(0, maxElements + 1));
          int result;
          if (!int.TryParse(poliz[index1].Remove(0, 3), out result))
            result = poliz[index1].EndsWith("all") ? intList3.Count : 1;
          List<int> intList4 = new List<int>();
          foreach (int num in intList3)
          {
            if (intList4.Count < result)
            {
              if (num % 2 != 0)
                intList4.Add(num);
            }
            else
              break;
          }
          stringStack.Push("odd");
          source1.Push(intList4.ToArray());
        }
        else if (poliz[index1].StartsWith("even"))
        {
          List<int> intList5 = new List<int>();
          if (source1.Any<int[]>())
          {
            stringStack.Pop();
            intList5.AddRange((IEnumerable<int>) source1.Pop());
          }
          else
            intList5.AddRange(Enumerable.Range(0, maxElements + 1));
          int result;
          if (!int.TryParse(poliz[index1].Remove(0, 4), out result))
            result = poliz[index1].EndsWith("all") ? intList5.Count : 1;
          List<int> intList6 = new List<int>();
          foreach (int num in intList5)
          {
            if (intList6.Count < result)
            {
              if (num % 2 == 0)
                intList6.Add(num);
            }
            else
              break;
          }
          stringStack.Push("eve");
          source1.Push(intList6.ToArray());
        }
        else
        {
          if (poliz[index1] == "all")
          {
            if (elementsInCollection > 0)
            {
              if (numArray1 == null)
                numArray1 = ElementsFromCollection.GenerateRange(maxElements);
              source1.Push(numArray1);
            }
            else
              source1.Push(new int[0]);
          }
          else if (poliz[index1] == "end" || poliz[index1] == "last")
          {
            Stack<int[]> numArrayStack = source1;
            int[] numArray3;
            if (elementsInCollection <= 0)
              numArray3 = new int[0];
            else
              numArray3 = new int[1]{ maxElements };
            numArrayStack.Push(numArray3);
          }
          else
          {
            int num = int.Parse(poliz[index1]);
            Stack<int[]> numArrayStack = source1;
            int[] numArray4;
            if (num > maxElements)
              numArray4 = new int[0];
            else
              numArray4 = new int[1]{ num };
            numArrayStack.Push(numArray4);
          }
          stringStack.Push(poliz[index1]);
        }
      }
      return ((IEnumerable<int>) source1.Pop()).Distinct<int>().ToArray<int>();
    }
    catch (Exception ex)
    {
      string message = $"Invalid format of the collection numbers. ElementsInCollection: {elementsInCollection}. Path: {path}";
      ElementsFromCollection._log.Debug(ex, $"ElementsFromCollection -> Parse {Environment.NewLine}{message}");
      throw new Exception(message);
    }
  }

  private static int[] GenerateRange(int maxElements)
  {
    int[] range = new int[maxElements + 1];
    for (int index = 0; index < range.Length; ++index)
      range[index] = index;
    return range;
  }
}
