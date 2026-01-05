// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.HtmlAgilityPack.Trace
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.Zennolab.HtmlAgilityPack;

internal class Trace
{
  internal static Trace _current;

  internal static Trace Current
  {
    get
    {
      if (Trace._current == null)
        Trace._current = new Trace();
      return Trace._current;
    }
  }

  private void WriteLineIntern(string message, string category)
  {
  }

  public static void WriteLine(string message, string category)
  {
    Trace.Current.WriteLineIntern(message, category);
  }
}
