// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.Fizzler.IElementOps`1
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.Zennolab.Fizzler;

public interface IElementOps<TElement>
{
  Selector<TElement> Type(NamespacePrefix prefix, string name);

  Selector<TElement> Universal(NamespacePrefix prefix);

  Selector<TElement> Id(string id);

  Selector<TElement> Class(string clazz);

  Selector<TElement> AttributeExists(NamespacePrefix prefix, string name);

  Selector<TElement> AttributeExact(NamespacePrefix prefix, string name, string value);

  Selector<TElement> AttributeIncludes(NamespacePrefix prefix, string name, string value);

  Selector<TElement> AttributeDashMatch(NamespacePrefix prefix, string name, string value);

  Selector<TElement> AttributePrefixMatch(NamespacePrefix prefix, string name, string value);

  Selector<TElement> AttributeSuffixMatch(NamespacePrefix prefix, string name, string value);

  Selector<TElement> AttributeSubstring(NamespacePrefix prefix, string name, string value);

  Selector<TElement> FirstChild();

  Selector<TElement> LastChild();

  Selector<TElement> NthChild(int a, int b);

  Selector<TElement> OnlyChild();

  Selector<TElement> Empty();

  Selector<TElement> Child();

  Selector<TElement> Descendant();

  Selector<TElement> Adjacent();

  Selector<TElement> GeneralSibling();

  Selector<TElement> NthLastChild(int a, int b);
}
