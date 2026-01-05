// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.Fizzler.Systems.HtmlAgilityPack.HtmlNodeOps
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.Zennolab.HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Global.Zennolab.Fizzler.Systems.HtmlAgilityPack;

public class HtmlNodeOps : IElementOps<HtmlNode>
{
  public virtual Selector<HtmlNode> Type(NamespacePrefix prefix, string type)
  {
    return !prefix.IsSpecific ? (Selector<HtmlNode>) (nodes => nodes.Elements().Where<HtmlNode>((Func<HtmlNode, bool>) (n => n.Name == type))) : (Selector<HtmlNode>) (nodes => Enumerable.Empty<HtmlNode>());
  }

  public virtual Selector<HtmlNode> Universal(NamespacePrefix prefix)
  {
    return !prefix.IsSpecific ? (Selector<HtmlNode>) (nodes => nodes.Elements()) : (Selector<HtmlNode>) (nodes => Enumerable.Empty<HtmlNode>());
  }

  public virtual Selector<HtmlNode> Id(string id)
  {
    return (Selector<HtmlNode>) (nodes => nodes.Elements().Where<HtmlNode>((Func<HtmlNode, bool>) (n => n.Id == id)));
  }

  public virtual Selector<HtmlNode> Class(string clazz)
  {
    return (Selector<HtmlNode>) (nodes => nodes.Elements().Where<HtmlNode>((Func<HtmlNode, bool>) (n => ((IEnumerable<string>) n.GetAttributeValue("class", string.Empty).Split(' ')).Contains<string>(clazz))));
  }

  public virtual Selector<HtmlNode> AttributeExists(NamespacePrefix prefix, string name)
  {
    return !prefix.IsSpecific ? (Selector<HtmlNode>) (nodes => nodes.Elements().Where<HtmlNode>((Func<HtmlNode, bool>) (n => n.Attributes[name] != null))) : (Selector<HtmlNode>) (nodes => Enumerable.Empty<HtmlNode>());
  }

  public virtual Selector<HtmlNode> AttributeExact(
    NamespacePrefix prefix,
    string name,
    string value)
  {
    return !prefix.IsSpecific ? (Selector<HtmlNode>) (nodes => nodes.Elements().Select(n => new
    {
      n = n,
      a = n.Attributes[name]
    }).Where(_param1 => _param1.a != null && _param1.a.Value == value).Select(_param1 => _param1.n)) : (Selector<HtmlNode>) (nodes => Enumerable.Empty<HtmlNode>());
  }

  public virtual Selector<HtmlNode> AttributeIncludes(
    NamespacePrefix prefix,
    string name,
    string value)
  {
    return !prefix.IsSpecific ? (Selector<HtmlNode>) (nodes => nodes.Elements().Select(n => new
    {
      n = n,
      a = n.Attributes[name]
    }).Where(_param1 =>
    {
      if (_param1.a == null)
        return false;
      return ((IEnumerable<string>) _param1.a.Value.Split(' ')).Contains<string>(value);
    }).Select(_param1 => _param1.n)) : (Selector<HtmlNode>) (nodes => Enumerable.Empty<HtmlNode>());
  }

  public virtual Selector<HtmlNode> AttributeDashMatch(
    NamespacePrefix prefix,
    string name,
    string value)
  {
    return !prefix.IsSpecific && !string.IsNullOrEmpty(value) ? (Selector<HtmlNode>) (nodes => nodes.Elements().Select(n => new
    {
      n = n,
      a = n.Attributes[name]
    }).Where(_param1 =>
    {
      if (_param1.a == null)
        return false;
      return ((IEnumerable<string>) _param1.a.Value.Split('-')).Contains<string>(value);
    }).Select(_param1 => _param1.n)) : (Selector<HtmlNode>) (nodes => Enumerable.Empty<HtmlNode>());
  }

  public Selector<HtmlNode> AttributePrefixMatch(NamespacePrefix prefix, string name, string value)
  {
    return !prefix.IsSpecific && !string.IsNullOrEmpty(value) ? (Selector<HtmlNode>) (nodes => nodes.Elements().Select(n => new
    {
      n = n,
      a = n.Attributes[name]
    }).Where(_param1 => _param1.a != null && _param1.a.Value.StartsWith(value)).Select(_param1 => _param1.n)) : (Selector<HtmlNode>) (nodes => Enumerable.Empty<HtmlNode>());
  }

  public Selector<HtmlNode> AttributeSuffixMatch(NamespacePrefix prefix, string name, string value)
  {
    return !prefix.IsSpecific && !string.IsNullOrEmpty(value) ? (Selector<HtmlNode>) (nodes => nodes.Elements().Select(n => new
    {
      n = n,
      a = n.Attributes[name]
    }).Where(_param1 => _param1.a != null && _param1.a.Value.EndsWith(value)).Select(_param1 => _param1.n)) : (Selector<HtmlNode>) (nodes => Enumerable.Empty<HtmlNode>());
  }

  public Selector<HtmlNode> AttributeSubstring(NamespacePrefix prefix, string name, string value)
  {
    return !prefix.IsSpecific && !string.IsNullOrEmpty(value) ? (Selector<HtmlNode>) (nodes => nodes.Elements().Select(n => new
    {
      n = n,
      a = n.Attributes[name]
    }).Where(_param1 => _param1.a != null && _param1.a.Value.Contains(value)).Select(_param1 => _param1.n)) : (Selector<HtmlNode>) (nodes => Enumerable.Empty<HtmlNode>());
  }

  public virtual Selector<HtmlNode> FirstChild()
  {
    return (Selector<HtmlNode>) (nodes => nodes.Where<HtmlNode>((Func<HtmlNode, bool>) (n => !n.ElementsBeforeSelf().Any<HtmlNode>())));
  }

  public virtual Selector<HtmlNode> LastChild()
  {
    return (Selector<HtmlNode>) (nodes => nodes.Where<HtmlNode>((Func<HtmlNode, bool>) (n => n.ParentNode.NodeType != HtmlNodeType.Document && !n.ElementsAfterSelf().Any<HtmlNode>())));
  }

  public virtual Selector<HtmlNode> NthChild(int a, int b)
  {
    if (a != 1)
      throw new NotSupportedException("The nth-child(an+b) selector where a is not 1 is not supported.");
    return (Selector<HtmlNode>) (nodes => nodes.Select(n => new
    {
      n = n,
      elements = n.ParentNode.Elements().Take<HtmlNode>(b).ToArray<HtmlNode>()
    }).Where(_param1 => _param1.elements.Length == b && ((IEnumerable<HtmlNode>) _param1.elements).Last<HtmlNode>().Equals((object) _param1.n)).Select(_param1 => _param1.n));
  }

  public virtual Selector<HtmlNode> OnlyChild()
  {
    return (Selector<HtmlNode>) (nodes => nodes.Where<HtmlNode>((Func<HtmlNode, bool>) (n => n.ParentNode.NodeType != HtmlNodeType.Document && !n.ElementsAfterSelf().Concat<HtmlNode>(n.ElementsBeforeSelf()).Any<HtmlNode>())));
  }

  public virtual Selector<HtmlNode> Empty()
  {
    return (Selector<HtmlNode>) (nodes => nodes.Elements().Where<HtmlNode>((Func<HtmlNode, bool>) (n => n.ChildNodes.Count == 0)));
  }

  public virtual Selector<HtmlNode> Child()
  {
    return (Selector<HtmlNode>) (nodes => nodes.SelectMany<HtmlNode, HtmlNode>((Func<HtmlNode, IEnumerable<HtmlNode>>) (n => n.Elements())));
  }

  public virtual Selector<HtmlNode> Descendant()
  {
    return (Selector<HtmlNode>) (nodes => nodes.SelectMany<HtmlNode, HtmlNode>((Func<HtmlNode, IEnumerable<HtmlNode>>) (n => n.Descendants().Elements())));
  }

  public virtual Selector<HtmlNode> Adjacent()
  {
    return (Selector<HtmlNode>) (nodes => nodes.SelectMany<HtmlNode, HtmlNode>((Func<HtmlNode, IEnumerable<HtmlNode>>) (n => n.ElementsAfterSelf().Take<HtmlNode>(1))));
  }

  public virtual Selector<HtmlNode> GeneralSibling()
  {
    return (Selector<HtmlNode>) (nodes => nodes.SelectMany<HtmlNode, HtmlNode>((Func<HtmlNode, IEnumerable<HtmlNode>>) (n => n.ElementsAfterSelf())));
  }

  public Selector<HtmlNode> NthLastChild(int a, int b)
  {
    if (a != 1)
      throw new NotSupportedException("The nth-last-child(an+b) selector where a is not 1 is not supported.");
    return (Selector<HtmlNode>) (nodes => nodes.Select(n => new
    {
      n = n,
      elements = n.ParentNode.Elements().Skip<HtmlNode>(Math.Max(0, n.ParentNode.Elements().Count<HtmlNode>() - b)).Take<HtmlNode>(b).ToArray<HtmlNode>()
    }).Where(_param1 => _param1.elements.Length == b && ((IEnumerable<HtmlNode>) _param1.elements).First<HtmlNode>().Equals((object) _param1.n)).Select(_param1 => _param1.n));
  }
}
