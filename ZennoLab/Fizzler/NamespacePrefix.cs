// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.Fizzler.NamespacePrefix
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.Zennolab.Fizzler;

[Serializable]
public struct NamespacePrefix
{
  public static readonly NamespacePrefix None = new NamespacePrefix((string) null);
  public static readonly NamespacePrefix Empty = new NamespacePrefix(string.Empty);
  public static readonly NamespacePrefix Any = new NamespacePrefix("*");

  public NamespacePrefix(string text)
    : this()
  {
    this.Text = text;
  }

  public string Text { get; }

  public bool IsNone => this.Text == null;

  public bool IsAny => !this.IsNone && this.Text.Length == 1 && this.Text[0] == '*';

  public bool IsEmpty => !this.IsNone && this.Text.Length == 0;

  public bool IsSpecific => !this.IsNone && !this.IsAny;

  public override bool Equals(object obj) => obj is NamespacePrefix other && this.Equals(other);

  public bool Equals(NamespacePrefix other) => this.Text == other.Text;

  public override int GetHashCode() => !this.IsNone ? this.Text.GetHashCode() : 0;

  public override string ToString() => !this.IsNone ? this.Text : "(none)";

  public string Format(string name)
  {
    switch (name)
    {
      case null:
        throw new ArgumentNullException(nameof (name));
      case "":
        throw new ArgumentException((string) null, nameof (name));
      default:
        return this.Text + (this.IsNone ? (string) null : "|") + name;
    }
  }
}
