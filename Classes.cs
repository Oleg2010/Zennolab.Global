// Decompiled with JetBrains decompiler
// Type: Global.Classes
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.SpecialClass;
using System;
using System.Collections.Generic;

#nullable disable
namespace Global;

public static class Classes
{
  public static Random rnd = new Random(Environment.TickCount);
  public static MyUserAgent globalUserAgent = new MyUserAgent();

  public static List<int> GetDiapason(string value, int countOfStrings)
  {
    int num1 = 0;
    int num2 = 0;
    int num3 = -32;
    bool flag = false;
    List<int> diapason = new List<int>(1);
    if (countOfStrings == 0)
    {
      num3 = -16;
    }
    else
    {
      try
      {
        string[] strArray1 = value.Split(';');
        if (strArray1.Length == 1)
        {
          strArray1[0] = strArray1[0].ToLower();
          if (strArray1[0] == "-1" || strArray1[0] == "all" || strArray1[0] == "end" || strArray1[0].StartsWith("random"))
          {
            if (strArray1[0] == "-1" || strArray1[0] == "all")
            {
              num1 = 0;
              num2 = countOfStrings;
            }
            if (strArray1[0] == "end")
            {
              num1 = countOfStrings - 1;
              num2 = countOfStrings;
            }
            if (strArray1[0].StartsWith("random"))
            {
              flag = true;
              strArray1[0] = strArray1[0].Remove(0, 6);
              if (strArray1[0].Length > 0)
              {
                if (strArray1[0].Contains(":"))
                {
                  string[] strArray2 = strArray1[0].Split(':');
                  int int32 = Convert.ToInt32(Classes.rnd.Next(strArray2.Length));
                  if (int32 > countOfStrings)
                    num3 = -16;
                  else
                    diapason.Add(int32);
                }
                else
                {
                  int int32 = Convert.ToInt32(strArray1[0]);
                  if (int32 > countOfStrings)
                  {
                    num3 = -16;
                  }
                  else
                  {
                    diapason = new List<int>(int32);
                    List<int> intList = new List<int>(countOfStrings);
                    for (int index = 0; index < countOfStrings; ++index)
                      intList.Add(index);
                    for (int index1 = 0; index1 < int32; ++index1)
                    {
                      int index2 = Classes.rnd.Next(intList.Count);
                      diapason.Add(intList[index2]);
                      intList.RemoveRange(index2, 1);
                    }
                  }
                }
              }
              else
                diapason.Add(Classes.rnd.Next(countOfStrings));
            }
          }
          else
          {
            num1 = Convert.ToInt32(strArray1[0]);
            num2 = num1 + 1;
          }
        }
        else
        {
          if (strArray1.Length == 0)
            num3 = -16;
          strArray1[0] = strArray1[0].ToLower();
          strArray1[1] = strArray1[1].ToLower();
          num1 = !(strArray1[0] == "end") ? Convert.ToInt32(strArray1[0]) : countOfStrings - 1;
          num2 = strArray1[1] == "end" || strArray1[1] == "-1" ? countOfStrings : Convert.ToInt32(strArray1[1]) + 1;
        }
      }
      catch
      {
        num3 = -16;
      }
    }
    if (!flag)
    {
      if (num1 < 0 || num2 <= 0 || num2 > countOfStrings || num1 >= countOfStrings || num1 >= num2)
      {
        num3 = -16;
      }
      else
      {
        diapason = new List<int>(num2 - num1);
        for (int index = num1; index < num2; ++index)
          diapason.Add(index);
      }
    }
    diapason.Insert(0, num3);
    return diapason;
  }

  public enum StringNumberReserv
  {
    NoError = -32, // 0xFFFFFFE0
    Error = -16, // 0xFFFFFFF0
    Random = -3, // 0xFFFFFFFD
    End = -1, // 0xFFFFFFFF
  }
}
