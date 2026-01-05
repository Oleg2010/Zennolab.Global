// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.Fizzler.SelectorGeneratorTee
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.Zennolab.Fizzler;

public sealed class SelectorGeneratorTee : ISelectorGenerator
{
  public ISelectorGenerator Primary { get; }

  public ISelectorGenerator Secondary { get; }

  public SelectorGeneratorTee(ISelectorGenerator primary, ISelectorGenerator secondary)
  {
    this.Primary = primary ?? throw new ArgumentNullException(nameof (primary));
    this.Secondary = secondary ?? throw new ArgumentNullException(nameof (secondary));
  }

  public void OnInit()
  {
    this.Primary.OnInit();
    this.Secondary.OnInit();
  }

  public void OnClose()
  {
    this.Primary.OnClose();
    this.Secondary.OnClose();
  }

  public void OnSelector()
  {
    this.Primary.OnSelector();
    this.Secondary.OnSelector();
  }

  public void Type(NamespacePrefix prefix, string type)
  {
    this.Primary.Type(prefix, type);
    this.Secondary.Type(prefix, type);
  }

  public void Universal(NamespacePrefix prefix)
  {
    this.Primary.Universal(prefix);
    this.Secondary.Universal(prefix);
  }

  public void Id(string id)
  {
    this.Primary.Id(id);
    this.Secondary.Id(id);
  }

  public void Class(string clazz)
  {
    this.Primary.Class(clazz);
    this.Secondary.Class(clazz);
  }

  public void AttributeExists(NamespacePrefix prefix, string name)
  {
    this.Primary.AttributeExists(prefix, name);
    this.Secondary.AttributeExists(prefix, name);
  }

  public void AttributeExact(NamespacePrefix prefix, string name, string value)
  {
    this.Primary.AttributeExact(prefix, name, value);
    this.Secondary.AttributeExact(prefix, name, value);
  }

  public void AttributeIncludes(NamespacePrefix prefix, string name, string value)
  {
    this.Primary.AttributeIncludes(prefix, name, value);
    this.Secondary.AttributeIncludes(prefix, name, value);
  }

  public void AttributeDashMatch(NamespacePrefix prefix, string name, string value)
  {
    this.Primary.AttributeDashMatch(prefix, name, value);
    this.Secondary.AttributeDashMatch(prefix, name, value);
  }

  public void AttributePrefixMatch(NamespacePrefix prefix, string name, string value)
  {
    this.Primary.AttributePrefixMatch(prefix, name, value);
    this.Secondary.AttributePrefixMatch(prefix, name, value);
  }

  public void AttributeSuffixMatch(NamespacePrefix prefix, string name, string value)
  {
    this.Primary.AttributeSuffixMatch(prefix, name, value);
    this.Secondary.AttributeSuffixMatch(prefix, name, value);
  }

  public void AttributeSubstring(NamespacePrefix prefix, string name, string value)
  {
    this.Primary.AttributeSubstring(prefix, name, value);
    this.Secondary.AttributeSubstring(prefix, name, value);
  }

  public void FirstChild()
  {
    this.Primary.FirstChild();
    this.Secondary.FirstChild();
  }

  public void LastChild()
  {
    this.Primary.LastChild();
    this.Secondary.LastChild();
  }

  public void NthChild(int a, int b)
  {
    this.Primary.NthChild(a, b);
    this.Secondary.NthChild(a, b);
  }

  public void OnlyChild()
  {
    this.Primary.OnlyChild();
    this.Secondary.OnlyChild();
  }

  public void Empty()
  {
    this.Primary.Empty();
    this.Secondary.Empty();
  }

  public void Child()
  {
    this.Primary.Child();
    this.Secondary.Child();
  }

  public void Descendant()
  {
    this.Primary.Descendant();
    this.Secondary.Descendant();
  }

  public void Adjacent()
  {
    this.Primary.Adjacent();
    this.Secondary.Adjacent();
  }

  public void GeneralSibling()
  {
    this.Primary.GeneralSibling();
    this.Secondary.GeneralSibling();
  }

  public void NthLastChild(int a, int b)
  {
    this.Primary.NthLastChild(a, b);
    this.Secondary.NthLastChild(a, b);
  }
}
