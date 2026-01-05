// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.Fizzler.SelectorGenerator`1
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Global.Zennolab.Fizzler;

public class SelectorGenerator<TElement> : ISelectorGenerator
{
  private readonly IEqualityComparer<TElement> _equalityComparer;
  private readonly Stack<Global.Zennolab.Fizzler.Selector<TElement>> _selectors;

  public SelectorGenerator(IElementOps<TElement> ops)
    : this(ops, (IEqualityComparer<TElement>) null)
  {
  }

  public SelectorGenerator(IElementOps<TElement> ops, IEqualityComparer<TElement> equalityComparer)
  {
    this.Ops = ops ?? throw new ArgumentNullException(nameof (ops));
    this._equalityComparer = equalityComparer ?? (IEqualityComparer<TElement>) EqualityComparer<TElement>.Default;
    this._selectors = new Stack<Global.Zennolab.Fizzler.Selector<TElement>>();
  }

  public Global.Zennolab.Fizzler.Selector<TElement> Selector { get; private set; }

  public IElementOps<TElement> Ops { get; }

  public IEnumerable<Global.Zennolab.Fizzler.Selector<TElement>> GetSelectors()
  {
    Stack<Global.Zennolab.Fizzler.Selector<TElement>> selectors = this._selectors;
    Global.Zennolab.Fizzler.Selector<TElement> selector = this.Selector;
    return selector != null ? selectors.Concat<Global.Zennolab.Fizzler.Selector<TElement>>(Enumerable.Repeat<Global.Zennolab.Fizzler.Selector<TElement>>(selector, 1)) : selectors.Select<Global.Zennolab.Fizzler.Selector<TElement>, Global.Zennolab.Fizzler.Selector<TElement>>((Func<Global.Zennolab.Fizzler.Selector<TElement>, Global.Zennolab.Fizzler.Selector<TElement>>) (s => s));
  }

  protected void Add(Global.Zennolab.Fizzler.Selector<TElement> selector)
  {
    if (selector == null)
      throw new ArgumentNullException(nameof (selector));
    Global.Zennolab.Fizzler.Selector<TElement> top = this.Selector;
    this.Selector = top == null ? selector : (Global.Zennolab.Fizzler.Selector<TElement>) (elements => selector(top(elements)));
  }

  public virtual void OnInit()
  {
    this._selectors.Clear();
    this.Selector = (Global.Zennolab.Fizzler.Selector<TElement>) null;
  }

  public virtual void OnSelector()
  {
    if (this.Selector != null)
      this._selectors.Push(this.Selector);
    this.Selector = (Global.Zennolab.Fizzler.Selector<TElement>) null;
  }

  public virtual void OnClose()
  {
    Global.Zennolab.Fizzler.Selector<TElement> sum = this.GetSelectors().Aggregate<Global.Zennolab.Fizzler.Selector<TElement>>((Func<Global.Zennolab.Fizzler.Selector<TElement>, Global.Zennolab.Fizzler.Selector<TElement>, Global.Zennolab.Fizzler.Selector<TElement>>) ((a, b) => (Global.Zennolab.Fizzler.Selector<TElement>) (elements => a(elements).Concat<TElement>(b(elements)))));
    Global.Zennolab.Fizzler.Selector<TElement> normalize = this.Ops.Descendant();
    this.Selector = (Global.Zennolab.Fizzler.Selector<TElement>) (elements => sum(normalize(elements)).Distinct<TElement>(this._equalityComparer));
    this._selectors.Clear();
  }

  public virtual void Id(string id) => this.Add(this.Ops.Id(id));

  public virtual void Class(string clazz) => this.Add(this.Ops.Class(clazz));

  public virtual void Type(NamespacePrefix prefix, string type)
  {
    this.Add(this.Ops.Type(prefix, type));
  }

  public virtual void Universal(NamespacePrefix prefix) => this.Add(this.Ops.Universal(prefix));

  public virtual void AttributeExists(NamespacePrefix prefix, string name)
  {
    this.Add(this.Ops.AttributeExists(prefix, name));
  }

  public virtual void AttributeExact(NamespacePrefix prefix, string name, string value)
  {
    this.Add(this.Ops.AttributeExact(prefix, name, value));
  }

  public virtual void AttributeIncludes(NamespacePrefix prefix, string name, string value)
  {
    this.Add(this.Ops.AttributeIncludes(prefix, name, value));
  }

  public virtual void AttributeDashMatch(NamespacePrefix prefix, string name, string value)
  {
    this.Add(this.Ops.AttributeDashMatch(prefix, name, value));
  }

  public void AttributePrefixMatch(NamespacePrefix prefix, string name, string value)
  {
    this.Add(this.Ops.AttributePrefixMatch(prefix, name, value));
  }

  public void AttributeSuffixMatch(NamespacePrefix prefix, string name, string value)
  {
    this.Add(this.Ops.AttributeSuffixMatch(prefix, name, value));
  }

  public void AttributeSubstring(NamespacePrefix prefix, string name, string value)
  {
    this.Add(this.Ops.AttributeSubstring(prefix, name, value));
  }

  public virtual void FirstChild() => this.Add(this.Ops.FirstChild());

  public virtual void LastChild() => this.Add(this.Ops.LastChild());

  public virtual void NthChild(int a, int b) => this.Add(this.Ops.NthChild(a, b));

  public virtual void OnlyChild() => this.Add(this.Ops.OnlyChild());

  public virtual void Empty() => this.Add(this.Ops.Empty());

  public virtual void Child() => this.Add(this.Ops.Child());

  public virtual void Descendant() => this.Add(this.Ops.Descendant());

  public virtual void Adjacent() => this.Add(this.Ops.Adjacent());

  public virtual void GeneralSibling() => this.Add(this.Ops.GeneralSibling());

  public void NthLastChild(int a, int b) => this.Add(this.Ops.NthLastChild(a, b));
}
