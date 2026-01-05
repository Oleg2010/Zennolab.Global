// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.HtmlAgilityPack.HtmlConsoleListener
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Diagnostics;

#nullable disable
namespace Global.Zennolab.HtmlAgilityPack;

internal class HtmlConsoleListener : TraceListener
{
  public override void Write(string Message) => this.Write(Message, "");

  public override void Write(string Message, string Category)
  {
    Console.Write($"T:{Category}: {Message}");
  }

  public override void WriteLine(string Message) => this.Write(Message + "\n");

  public override void WriteLine(string Message, string Category)
  {
    this.Write(Message + "\n", Category);
  }
}
