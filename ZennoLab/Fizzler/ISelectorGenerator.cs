// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.Fizzler.ISelectorGenerator
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.Zennolab.Fizzler;

public interface ISelectorGenerator
{
  void OnInit();

  void OnClose();

  void OnSelector();

  void Type(NamespacePrefix prefix, string name);

  void Universal(NamespacePrefix prefix);

  void Id(string id);

  void Class(string clazz);

  void AttributeExists(NamespacePrefix prefix, string name);

  void AttributeExact(NamespacePrefix prefix, string name, string value);

  void AttributeIncludes(NamespacePrefix prefix, string name, string value);

  void AttributeDashMatch(NamespacePrefix prefix, string name, string value);

  void AttributePrefixMatch(NamespacePrefix prefix, string name, string value);

  void AttributeSuffixMatch(NamespacePrefix prefix, string name, string value);

  void AttributeSubstring(NamespacePrefix prefix, string name, string value);

  void FirstChild();

  void LastChild();

  void NthChild(int a, int b);

  void OnlyChild();

  void Empty();

  void Child();

  void Descendant();

  void Adjacent();

  void GeneralSibling();

  void NthLastChild(int a, int b);
}
