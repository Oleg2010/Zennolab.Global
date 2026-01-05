// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.Fizzler.Token
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.Zennolab.Fizzler;

public struct Token : IEquatable<Token>
{
  private static readonly Token _starToken = Token.Char('*');
  private static readonly Token _dotToken = Token.Char('.');
  private static readonly Token _colonToken = Token.Char(':');
  private static readonly Token _commaToken = Token.Char(',');
  private static readonly Token _rightParenthesisToken = Token.Char(')');
  private static readonly Token _equalsToken = Token.Char('=');
  private static readonly Token _pipeToken = Token.Char('|');
  private static readonly Token _leftBracketToken = Token.Char('[');
  private static readonly Token _rightBracketToken = Token.Char(']');

  public TokenKind Kind { get; }

  public string Text { get; }

  private Token(TokenKind kind, string text = null)
    : this()
  {
    this.Kind = kind;
    this.Text = text;
  }

  public static Token Eoi() => new Token(TokenKind.Eoi);

  public static Token Star() => Token._starToken;

  public static Token Dot() => Token._dotToken;

  public static Token Colon() => Token._colonToken;

  public static Token Comma() => Token._commaToken;

  public static Token RightParenthesis() => Token._rightParenthesisToken;

  public static Token Equals() => Token._equalsToken;

  public static Token LeftBracket() => Token._leftBracketToken;

  public static Token RightBracket() => Token._rightBracketToken;

  public static Token Pipe() => Token._pipeToken;

  public static Token Plus() => new Token(TokenKind.Plus);

  public static Token Greater() => new Token(TokenKind.Greater);

  public static Token Includes() => new Token(TokenKind.Includes);

  public static Token DashMatch() => new Token(TokenKind.DashMatch);

  public static Token PrefixMatch() => new Token(TokenKind.PrefixMatch);

  public static Token SuffixMatch() => new Token(TokenKind.SuffixMatch);

  public static Token SubstringMatch() => new Token(TokenKind.SubstringMatch);

  public static Token Tilde() => new Token(TokenKind.Tilde);

  public static Token Ident(string text)
  {
    Token.ValidateTextArgument(text);
    return new Token(TokenKind.Ident, text);
  }

  public static Token Integer(string text)
  {
    Token.ValidateTextArgument(text);
    return new Token(TokenKind.Integer, text);
  }

  public static Token Hash(string text)
  {
    Token.ValidateTextArgument(text);
    return new Token(TokenKind.Hash, text);
  }

  public static Token WhiteSpace(string space)
  {
    Token.ValidateTextArgument(space);
    return new Token(TokenKind.WhiteSpace, space);
  }

  public static Token String(string text) => new Token(TokenKind.String, text ?? string.Empty);

  public static Token Function(string text)
  {
    Token.ValidateTextArgument(text);
    return new Token(TokenKind.Function, text);
  }

  public static Token Char(char ch) => new Token(TokenKind.Char, ch.ToString());

  public override bool Equals(object obj) => obj is Token other && this.Equals(other);

  public override int GetHashCode()
  {
    return this.Text != null ? this.Kind.GetHashCode() ^ this.Text.GetHashCode() : this.Kind.GetHashCode();
  }

  public bool Equals(Token other) => this.Kind == other.Kind && this.Text == other.Text;

  public override string ToString()
  {
    return this.Text != null ? $"{this.Kind.ToString()}: {this.Text}" : this.Kind.ToString();
  }

  public static bool operator ==(Token a, Token b) => a.Equals(b);

  public static bool operator !=(Token a, Token b) => !a.Equals(b);

  private static void ValidateTextArgument(string text)
  {
    switch (text)
    {
      case null:
        throw new ArgumentNullException(nameof (text));
      case "":
        throw new ArgumentException((string) null, nameof (text));
    }
  }
}
