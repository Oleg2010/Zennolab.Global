// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.Fizzler.Systems.HtmlAgilityPack.HtmlNodeExtensions
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.Zennolab.HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

#nullable disable
namespace Global.Zennolab.Fizzler.Systems.HtmlAgilityPack;

public static class HtmlNodeExtensions
{
  public static bool IsElement(this HtmlNode node)
  {
    if (node == null)
      throw new ArgumentNullException(nameof (node));
    return node.NodeType == HtmlNodeType.Element;
  }

  public static IEnumerable<HtmlNode> Elements(this IEnumerable<HtmlNode> nodes)
  {
    return nodes != null ? nodes.Where<HtmlNode>((Func<HtmlNode, bool>) (n => n.IsElement())) : throw new ArgumentNullException(nameof (nodes));
  }

  public static IEnumerable<HtmlNode> Children(this HtmlNode node)
  {
    return node != null ? (IEnumerable<HtmlNode>) node.ChildNodes : throw new ArgumentNullException(nameof (node));
  }

  public static IEnumerable<HtmlNode> Elements(this HtmlNode node)
  {
    return node != null ? node.Children().Elements() : throw new ArgumentNullException(nameof (node));
  }

  public static IEnumerable<HtmlNode> ElementsAfterSelf(this HtmlNode node)
  {
    return node != null ? node.NodesAfterSelf().Elements() : throw new ArgumentNullException(nameof (node));
  }

  public static IEnumerable<HtmlNode> NodesAfterSelf(this HtmlNode node)
  {
    if (node == null)
      throw new ArgumentNullException(nameof (node));
    return _();

    IEnumerable<HtmlNode> _()
    {
      while ((node = node.NextSibling) != null)
        yield return node;
    }
  }

  public static IEnumerable<HtmlNode> ElementsBeforeSelf(this HtmlNode node)
  {
    return node != null ? node.NodesBeforeSelf().Elements() : throw new ArgumentNullException(nameof (node));
  }

  public static IEnumerable<HtmlNode> NodesBeforeSelf(this HtmlNode node)
  {
    if (node == null)
      throw new ArgumentNullException(nameof (node));
    return _();

    IEnumerable<HtmlNode> _()
    {
      while ((node = node.PreviousSibling) != null)
        yield return node;
    }
  }

  public static IEnumerable<HtmlNode> DescendantsAndSelf(this HtmlNode node)
  {
    return node != null ? Enumerable.Repeat<HtmlNode>(node, 1).Concat<HtmlNode>(node.Descendants()) : throw new ArgumentNullException(nameof (node));
  }

  public static IEnumerable<HtmlNode> Descendants(this HtmlNode node)
  {
    if (node == null)
      throw new ArgumentNullException(nameof (node));
    return _();

    IEnumerable<HtmlNode> _()
    {
      foreach (HtmlNode child in (IEnumerable<HtmlNode>) node.ChildNodes)
      {
        yield return child;
        foreach (HtmlNode descendant in child.Descendants())
          yield return descendant;
      }
    }
  }

  public static string GetBeginTagString(this HtmlNode node)
  {
    if (node == null)
      throw new ArgumentNullException(nameof (node));
    if (!node.IsElement())
      return string.Empty;
    StringBuilder stringBuilder = new StringBuilder().Append('<').Append(node.Name);
    foreach (HtmlAttribute attribute in (IEnumerable<HtmlAttribute>) node.Attributes)
      stringBuilder.Append(' ').Append(attribute.Name).Append("=\"").Append(HtmlDocument.HtmlEncode(attribute.Value)).Append('"');
    return stringBuilder.Append('>').ToString();
  }
}
