// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.HtmlAgilityPack.NameValuePair
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.Zennolab.HtmlAgilityPack;

internal class NameValuePair
{
  internal readonly string Name;
  internal string Value;

  internal NameValuePair()
  {
  }

  internal NameValuePair(string name)
    : this()
  {
    this.Name = name;
  }

  internal NameValuePair(string name, string value)
    : this(name)
  {
    this.Value = value;
  }
}
