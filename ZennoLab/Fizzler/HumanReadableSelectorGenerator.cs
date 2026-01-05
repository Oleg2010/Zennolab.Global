// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.Fizzler.HumanReadableSelectorGenerator
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.Zennolab.Fizzler;

public class HumanReadableSelectorGenerator : ISelectorGenerator
{
  private int _chainCount;

  public virtual void OnInit() => this.Text = (string) null;

  public string Text { get; private set; }

  public virtual void OnSelector()
  {
    if (string.IsNullOrEmpty(this.Text))
      this.Text = "Take all";
    else
      this.Text += " and select them. Combined with previous, take all";
  }

  public virtual void OnClose()
  {
    this.Text = this.Text.Trim();
    this.Text += " and select them.";
  }

  protected void Add(string selector)
  {
    string text = this.Text;
    string str = selector;
    if (str == null)
      throw new ArgumentNullException(nameof (selector));
    this.Text = text + str;
  }

  public void Type(NamespacePrefix prefix, string type) => this.Add($" <{type}> elements");

  public void Universal(NamespacePrefix prefix) => this.Add(" elements");

  public void Id(string id) => this.Add($" with an ID of '{id}'");

  void ISelectorGenerator.Class(string clazz) => this.Add($" with a class of '{clazz}'");

  public void AttributeExists(NamespacePrefix prefix, string name)
  {
    this.Add($" which have attribute {name} defined");
  }

  public void AttributeExact(NamespacePrefix prefix, string name, string value)
  {
    this.Add($" which have attribute {name} with a value of '{value}'");
  }

  public void AttributeIncludes(NamespacePrefix prefix, string name, string value)
  {
    this.Add($" which have attribute {name} that includes the word '{value}'");
  }

  public void AttributeDashMatch(NamespacePrefix prefix, string name, string value)
  {
    this.Add($" which have attribute {name} with a hyphen separated value matching '{value}'");
  }

  public void AttributePrefixMatch(NamespacePrefix prefix, string name, string value)
  {
    this.Add($" which have attribute {name} whose value begins with '{value}'");
  }

  public void AttributeSuffixMatch(NamespacePrefix prefix, string name, string value)
  {
    this.Add($" which have attribute {name} whose value ends with '{value}'");
  }

  public void AttributeSubstring(NamespacePrefix prefix, string name, string value)
  {
    this.Add($" which have attribute {name} whose value contains '{value}'");
  }

  public void FirstChild() => this.Add(" which are the first child of their parent");

  public void LastChild() => this.Add(" which are the last child of their parent");

  public void NthChild(int a, int b)
  {
    this.Add($" where the element has {a}n+{b}-1 sibling before it");
  }

  public void OnlyChild() => this.Add(" where the element is the only child");

  public void Empty() => this.Add(" where the element is empty");

  public void Child() => this.Add(", then take their immediate children which are");

  public void Descendant()
  {
    if (this._chainCount > 0)
    {
      this.Add(". With those, take only their descendants which are");
    }
    else
    {
      this.Add(", then take their descendants which are");
      ++this._chainCount;
    }
  }

  public void Adjacent() => this.Add(", then take their immediate siblings which are");

  public void GeneralSibling() => this.Add(", then take their siblings which are");

  public void NthLastChild(int a, int b)
  {
    this.Add($" where the element has {a}n+{b}-1 sibling after it");
  }
}
