// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.HtmlAgilityPack.EncodingFoundException
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Text;

#nullable disable
namespace Global.Zennolab.HtmlAgilityPack;

internal class EncodingFoundException : Exception
{
  private Encoding _encoding;

  internal EncodingFoundException(Encoding encoding) => this._encoding = encoding;

  internal Encoding Encoding => this._encoding;
}
