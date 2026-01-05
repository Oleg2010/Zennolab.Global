// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.Fizzler.Systems.HtmlAgilityPack.HtmlDocumentExtensions
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.Zennolab.HtmlAgilityPack;
using System;
using System.Collections.Generic;

#nullable disable
namespace Global.Zennolab.Fizzler.Systems.HtmlAgilityPack;

public static class HtmlDocumentExtensions
{
  private static readonly object _lock = new object();
  private static Dictionary<string, HtmlElementFlag> _defaultElementFlags;

  public static void LoadHtml2(this HtmlDocument document, string html)
  {
    if (document == null)
      throw new ArgumentNullException(nameof (document));
    document.LoadHtmlWithElementFlags(html, (IEnumerable<KeyValuePair<string, HtmlElementFlag>>) HtmlDocumentExtensions.DefaultElementFlags);
  }

  public static void Load2(this HtmlDocument document, string path)
  {
    if (document == null)
      throw new ArgumentNullException(nameof (document));
    document.LoadWithElementFlags(path, (IEnumerable<KeyValuePair<string, HtmlElementFlag>>) HtmlDocumentExtensions.DefaultElementFlags);
  }

  public static void LoadHtmlWithElementFlags(
    this HtmlDocument document,
    string html,
    IEnumerable<KeyValuePair<string, HtmlElementFlag>> flags)
  {
    if (document == null)
      throw new ArgumentNullException(nameof (document));
    lock (HtmlDocumentExtensions._lock)
      HtmlDocumentExtensions.LoadWithElementFlags(flags, (HtmlDocumentExtensions.LoadHandler) (() => document.LoadHtml(html)));
  }

  public static void LoadWithElementFlags(
    this HtmlDocument document,
    string path,
    IEnumerable<KeyValuePair<string, HtmlElementFlag>> flags)
  {
    if (document == null)
      throw new ArgumentNullException(nameof (document));
    lock (HtmlDocumentExtensions._lock)
      HtmlDocumentExtensions.LoadWithElementFlags(flags, (HtmlDocumentExtensions.LoadHandler) (() => document.Load(path)));
  }

  private static void LoadWithElementFlags(
    IEnumerable<KeyValuePair<string, HtmlElementFlag>> flags,
    HtmlDocumentExtensions.LoadHandler loader)
  {
    Dictionary<string, HtmlElementFlag> source = (Dictionary<string, HtmlElementFlag>) null;
    try
    {
      if (flags != null)
      {
        source = HtmlNode.ElementsFlags.Clone<string, HtmlElementFlag>();
        HtmlNode.ElementsFlags.Reload<string, HtmlElementFlag>(flags);
      }
      loader();
    }
    finally
    {
      if (source != null)
        HtmlNode.ElementsFlags.Reload<string, HtmlElementFlag>((IEnumerable<KeyValuePair<string, HtmlElementFlag>>) source);
    }
  }

  private static Dictionary<TKey, TValue> Clone<TKey, TValue>(this Dictionary<TKey, TValue> source)
  {
    return new Dictionary<TKey, TValue>((IDictionary<TKey, TValue>) source, source.Comparer);
  }

  private static void Reload<TKey, TValue>(
    this IDictionary<TKey, TValue> target,
    IEnumerable<KeyValuePair<TKey, TValue>> source)
  {
    target.Clear();
    foreach (KeyValuePair<TKey, TValue> keyValuePair in source)
      target[keyValuePair.Key] = keyValuePair.Value;
  }

  private static Dictionary<string, HtmlElementFlag> DefaultElementFlags
  {
    get
    {
      if (HtmlDocumentExtensions._defaultElementFlags == null)
      {
        Dictionary<string, HtmlElementFlag> dictionary = HtmlNode.ElementsFlags.Clone<string, HtmlElementFlag>();
        dictionary["form"] |= HtmlElementFlag.Closed;
        HtmlDocumentExtensions._defaultElementFlags = dictionary;
      }
      return HtmlDocumentExtensions._defaultElementFlags;
    }
  }

  private delegate void LoadHandler();
}
