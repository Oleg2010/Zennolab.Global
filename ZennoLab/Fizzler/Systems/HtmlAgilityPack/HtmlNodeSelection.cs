// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.Fizzler.Systems.HtmlAgilityPack.HtmlNodeSelection
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.Zennolab.HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Global.Zennolab.Fizzler.Systems.HtmlAgilityPack;

public static class HtmlNodeSelection
{
  private static readonly HtmlNodeOps _ops = new HtmlNodeOps();
  [ThreadStatic]
  private static Func<string, Func<HtmlNode, IEnumerable<HtmlNode>>> _defaultCachingCompiler;

  public static HtmlNode QuerySelector(this HtmlNode node, string selector)
  {
    return node.QuerySelectorAll(selector).FirstOrDefault<HtmlNode>();
  }

  public static IEnumerable<HtmlNode> QuerySelectorAll(this HtmlNode node, string selector)
  {
    return node.QuerySelectorAll(selector, (Func<string, Func<HtmlNode, IEnumerable<HtmlNode>>>) null);
  }

  public static IEnumerable<HtmlNode> QuerySelectorAll(
    this HtmlNode node,
    string selector,
    Func<string, Func<HtmlNode, IEnumerable<HtmlNode>>> compiler)
  {
    if (node == null)
      throw new ArgumentNullException(nameof (node));
    if (selector == null)
      throw new ArgumentNullException(nameof (selector));
    return (compiler ?? new Func<string, Func<HtmlNode, IEnumerable<HtmlNode>>>(HtmlNodeSelection.Compile))(selector)(node);
  }

  public static Func<HtmlNode, IEnumerable<HtmlNode>> Compile(string selector)
  {
    if (selector == null)
      throw new ArgumentNullException(nameof (selector));
    Selector<HtmlNode> compiled = Parser.Parse<SelectorGenerator<HtmlNode>>(selector, new SelectorGenerator<HtmlNode>((IElementOps<HtmlNode>) HtmlNodeSelection._ops)).Selector;
    return (Func<HtmlNode, IEnumerable<HtmlNode>>) (node => compiled(Enumerable.Repeat<HtmlNode>(node, 1)));
  }

  private static Func<string, Func<HtmlNode, IEnumerable<HtmlNode>>> DefaultCachingCompiler
  {
    get
    {
      return HtmlNodeSelection._defaultCachingCompiler ?? (HtmlNodeSelection._defaultCachingCompiler = HtmlNodeSelection.CreateCachingCompiler());
    }
  }

  public static Func<HtmlNode, IEnumerable<HtmlNode>> CachableCompile(string selector)
  {
    return HtmlNodeSelection.DefaultCachingCompiler(selector);
  }

  public static Func<string, Func<HtmlNode, IEnumerable<HtmlNode>>> CreateCachingCompiler()
  {
    return HtmlNodeSelection.CreateCachingCompiler((IDictionary<string, Func<HtmlNode, IEnumerable<HtmlNode>>>) null);
  }

  public static Func<string, Func<HtmlNode, IEnumerable<HtmlNode>>> CreateCachingCompiler(
    IDictionary<string, Func<HtmlNode, IEnumerable<HtmlNode>>> cache)
  {
    return SelectorsCachingCompiler.Create<Func<HtmlNode, IEnumerable<HtmlNode>>>(new Func<string, Func<HtmlNode, IEnumerable<HtmlNode>>>(HtmlNodeSelection.Compile), cache);
  }
}
