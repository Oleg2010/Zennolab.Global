// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.HtmlAgilityPack.HtmlCmdLine
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.Zennolab.HtmlAgilityPack;

internal class HtmlCmdLine
{
  internal static bool Help = false;

  static HtmlCmdLine() => HtmlCmdLine.ParseArgs();

  internal static string GetOption(string name, string def)
  {
    string ArgValue = def;
    string[] commandLineArgs = Environment.GetCommandLineArgs();
    for (int index = 1; index < commandLineArgs.Length; ++index)
      HtmlCmdLine.GetStringArg(commandLineArgs[index], name, ref ArgValue);
    return ArgValue;
  }

  internal static string GetOption(int index, string def)
  {
    string ArgValue = def;
    string[] commandLineArgs = Environment.GetCommandLineArgs();
    int num = 0;
    for (int index1 = 1; index1 < commandLineArgs.Length; ++index1)
    {
      if (HtmlCmdLine.GetStringArg(commandLineArgs[index1], ref ArgValue))
      {
        if (index == num)
          return ArgValue;
        ArgValue = def;
        ++num;
      }
    }
    return ArgValue;
  }

  internal static bool GetOption(string name, bool def)
  {
    bool ArgValue = def;
    string[] commandLineArgs = Environment.GetCommandLineArgs();
    for (int index = 1; index < commandLineArgs.Length; ++index)
      HtmlCmdLine.GetBoolArg(commandLineArgs[index], name, ref ArgValue);
    return ArgValue;
  }

  internal static int GetOption(string name, int def)
  {
    int ArgValue = def;
    string[] commandLineArgs = Environment.GetCommandLineArgs();
    for (int index = 1; index < commandLineArgs.Length; ++index)
      HtmlCmdLine.GetIntArg(commandLineArgs[index], name, ref ArgValue);
    return ArgValue;
  }

  private static void GetBoolArg(string Arg, string Name, ref bool ArgValue)
  {
    if (Arg.Length < Name.Length + 1 || '/' != Arg[0] && '-' != Arg[0] || !(Arg.Substring(1, Name.Length).ToLower() == Name.ToLower()))
      return;
    ArgValue = true;
  }

  private static void GetIntArg(string Arg, string Name, ref int ArgValue)
  {
    if (Arg.Length < Name.Length + 3 || '/' != Arg[0] && '-' != Arg[0])
      return;
    if (!(Arg.Substring(1, Name.Length).ToLower() == Name.ToLower()))
      return;
    try
    {
      ArgValue = Convert.ToInt32(Arg.Substring(Name.Length + 2, Arg.Length - Name.Length - 2));
    }
    catch
    {
    }
  }

  private static bool GetStringArg(string Arg, ref string ArgValue)
  {
    if ('/' == Arg[0] || '-' == Arg[0])
      return false;
    ArgValue = Arg;
    return true;
  }

  private static void GetStringArg(string Arg, string Name, ref string ArgValue)
  {
    if (Arg.Length < Name.Length + 3 || '/' != Arg[0] && '-' != Arg[0] || !(Arg.Substring(1, Name.Length).ToLower() == Name.ToLower()))
      return;
    ArgValue = Arg.Substring(Name.Length + 2, Arg.Length - Name.Length - 2);
  }

  private static void ParseArgs()
  {
    string[] commandLineArgs = Environment.GetCommandLineArgs();
    for (int index = 1; index < commandLineArgs.Length; ++index)
    {
      HtmlCmdLine.GetBoolArg(commandLineArgs[index], "?", ref HtmlCmdLine.Help);
      HtmlCmdLine.GetBoolArg(commandLineArgs[index], "h", ref HtmlCmdLine.Help);
      HtmlCmdLine.GetBoolArg(commandLineArgs[index], "help", ref HtmlCmdLine.Help);
    }
  }
}
