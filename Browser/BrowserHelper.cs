// Decompiled with JetBrains decompiler
// Type: Global.Browser.BrowserHelper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using NLog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

#nullable disable
namespace Global.Browser;

public class BrowserHelper
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();

  public static void CheckFlashConfig(string path)
  {
    try
    {
      if (!File.Exists(path))
        return;
      bool flag1 = false;
      List<string> list = ((IEnumerable<string>) File.ReadAllLines(path)).ToList<string>();
      Regex regex1 = new Regex("DisableSockets\\s*=\\s*(\\d+)");
      Regex regex2 = new Regex("LocalStorageLimit\\s*=\\s*(\\d+)");
      bool flag2 = false;
      bool flag3 = false;
      for (int index = 0; index < list.Count; ++index)
      {
        string input = list[index];
        Match match1 = regex1.Match(input);
        if (match1.Success && match1.Groups.Count == 2)
        {
          flag2 = true;
          if (match1.Groups[1].Value.Trim() != "1")
          {
            list[index] = "DisableSockets=1";
            flag1 = true;
          }
        }
        Match match2 = regex2.Match(input);
        if (match2.Success && match2.Groups.Count == 2)
        {
          flag3 = true;
          if (match2.Groups[1].Value.Trim() != "1")
          {
            list[index] = "LocalStorageLimit=1";
            flag1 = true;
          }
        }
      }
      if (!flag2)
      {
        list.Add("DisableSockets=1");
        flag1 = true;
      }
      if (!flag3)
      {
        list.Add("LocalStorageLimit=1");
        flag1 = true;
      }
      if (!flag1)
        return;
      File.WriteAllLines(path, (IEnumerable<string>) list);
    }
    catch (Exception ex)
    {
      BrowserHelper._log.Debug(ex, "Error in CheckFlashConfig");
    }
  }
}
