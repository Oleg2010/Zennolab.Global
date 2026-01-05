// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.Fizzler.Parser
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

#nullable disable
namespace Global.Zennolab.Fizzler;

public sealed class Parser
{
  private readonly Reader<Token> _reader;
  private readonly ISelectorGenerator _generator;

  private Parser(Reader<Token> reader, ISelectorGenerator generator)
  {
    this._reader = reader;
    this._generator = generator;
  }

  public static TGenerator Parse<TGenerator>(string selectors, TGenerator generator) where TGenerator : ISelectorGenerator
  {
    return Parser.Parse<TGenerator, TGenerator>(selectors, generator, (Func<TGenerator, TGenerator>) (g => g));
  }

  public static T Parse<TGenerator, T>(
    string selectors,
    TGenerator generator,
    Func<TGenerator, T> resultor)
    where TGenerator : ISelectorGenerator
  {
    switch (selectors)
    {
      case null:
        throw new ArgumentNullException(nameof (selectors));
      case "":
        throw new ArgumentException((string) null, nameof (selectors));
      default:
        return Parser.Parse<TGenerator, T>(Tokener.Tokenize(selectors), generator, resultor);
    }
  }

  public static TGenerator Parse<TGenerator>(IEnumerable<Token> tokens, TGenerator generator) where TGenerator : ISelectorGenerator
  {
    return Parser.Parse<TGenerator, TGenerator>(tokens, generator, (Func<TGenerator, TGenerator>) (g => g));
  }

  public static T Parse<TGenerator, T>(
    IEnumerable<Token> tokens,
    TGenerator generator,
    Func<TGenerator, T> resultor)
    where TGenerator : ISelectorGenerator
  {
    if (tokens == null)
      throw new ArgumentNullException(nameof (tokens));
    if (resultor == null)
      throw new ArgumentNullException(nameof (resultor));
    new Parser(new Reader<Token>(tokens.GetEnumerator()), (ISelectorGenerator) generator).Parse();
    return resultor(generator);
  }

  private void Parse()
  {
    this._generator.OnInit();
    this.SelectorGroup();
    this._generator.OnClose();
  }

  private void SelectorGroup()
  {
    this.Selector();
    while (this.TryRead(Parser.ToTokenSpec(Token.Comma())).HasValue)
    {
      this.TryRead(Parser.ToTokenSpec(TokenKind.WhiteSpace));
      this.Selector();
    }
    this.Read(Parser.ToTokenSpec(TokenKind.Eoi));
  }

  private void Selector()
  {
    this._generator.OnSelector();
    this.SimpleSelectorSequence();
    while (this.TryCombinator())
      this.SimpleSelectorSequence();
  }

  private bool TryCombinator()
  {
    Token? nullable = this.TryRead(Parser.TokenSpecs.Plus_Greater_Tilde_WhiteSpace);
    if (!nullable.HasValue)
      return false;
    Token token = nullable.Value;
    if (token.Kind == TokenKind.WhiteSpace)
    {
      this._generator.Descendant();
    }
    else
    {
      token = nullable.Value;
      switch (token.Kind)
      {
        case TokenKind.Plus:
          this._generator.Adjacent();
          break;
        case TokenKind.Greater:
          this._generator.Child();
          break;
        case TokenKind.Tilde:
          this._generator.GeneralSibling();
          break;
      }
      this.TryRead(Parser.ToTokenSpec(TokenKind.WhiteSpace));
    }
    return true;
  }

  private void SimpleSelectorSequence()
  {
    bool flag = false;
    int num = 0;
    while (true)
    {
      Token? nullable = this.TryRead(Parser.TokenSpecs.Hash_Dot_LeftBracket_Colon);
      if (!nullable.HasValue)
      {
        if (!flag && num <= 0)
        {
          this.TypeSelectorOrUniversal();
          flag = true;
        }
        else
          break;
      }
      else
      {
        if (num == 0 && !flag)
          this._generator.Universal(NamespacePrefix.None);
        Token token = nullable.Value;
        if (token.Kind == TokenKind.Hash)
        {
          ISelectorGenerator generator = this._generator;
          token = nullable.Value;
          string text = token.Text;
          generator.Id(text);
        }
        else
        {
          this.Unread(nullable.Value);
          token = nullable.Value;
          switch (token.Text[0])
          {
            case '.':
              this.Class();
              break;
            case ':':
              this.Pseudo();
              break;
            case '[':
              this.Attrib();
              break;
            default:
              goto label_13;
          }
        }
      }
      ++num;
    }
    return;
label_13:
    throw new Exception("Internal error.");
  }

  private void Pseudo() => this.PseudoClass();

  private void PseudoClass()
  {
    this.Read(Parser.ToTokenSpec(Token.Colon()));
    if (this.TryFunctionalPseudo())
      return;
    string text = this.Read(Parser.ToTokenSpec(TokenKind.Ident)).Text;
    switch (text)
    {
      case "first-child":
        this._generator.FirstChild();
        break;
      case "last-child":
        this._generator.LastChild();
        break;
      case "only-child":
        this._generator.OnlyChild();
        break;
      case "empty":
        this._generator.Empty();
        break;
      default:
        throw new FormatException($"Unknown pseudo-class '{text}'. Use either first-child, last-child, only-child or empty.");
    }
  }

  private bool TryFunctionalPseudo()
  {
    Token? nullable = this.TryRead(Parser.ToTokenSpec(TokenKind.Function));
    if (!nullable.HasValue)
      return false;
    this.TryRead(Parser.ToTokenSpec(TokenKind.WhiteSpace));
    string text = nullable.Value.Text;
    switch (text)
    {
      case "nth-child":
        this.Nth();
        break;
      case "nth-last-child":
        this.NthLast();
        break;
      default:
        throw new FormatException($"Unknown functional pseudo '{text}'. Only nth-child and nth-last-child are supported.");
    }
    this.Read(Parser.ToTokenSpec(Token.RightParenthesis()));
    return true;
  }

  private void Nth() => this._generator.NthChild(1, this.NthB());

  private void NthLast() => this._generator.NthLastChild(1, this.NthB());

  private int NthB()
  {
    return int.Parse(this.Read(Parser.ToTokenSpec(TokenKind.Integer)).Text, (IFormatProvider) CultureInfo.InvariantCulture);
  }

  private void Attrib()
  {
    this.Read(Parser.ToTokenSpec(Token.LeftBracket()));
    NamespacePrefix prefix = this.TryNamespacePrefix() ?? NamespacePrefix.None;
    string text1 = this.Read(Parser.ToTokenSpec(TokenKind.Ident)).Text;
    bool flag = false;
    while (true)
    {
      Token? nullable = this.TryRead(Parser.TokenSpecs.Equals_Includes_DashMatch_PrefixMatch_SuffixMatch_SubstringMatch);
      if (nullable.HasValue)
      {
        flag = true;
        string text2 = this.Read(Parser.TokenSpecs.String_Ident).Text;
        if (nullable.Value == Token.Equals())
        {
          this._generator.AttributeExact(prefix, text1, text2);
        }
        else
        {
          switch (nullable.Value.Kind)
          {
            case TokenKind.Includes:
              this._generator.AttributeIncludes(prefix, text1, text2);
              continue;
            case TokenKind.DashMatch:
              this._generator.AttributeDashMatch(prefix, text1, text2);
              continue;
            case TokenKind.PrefixMatch:
              this._generator.AttributePrefixMatch(prefix, text1, text2);
              continue;
            case TokenKind.SuffixMatch:
              this._generator.AttributeSuffixMatch(prefix, text1, text2);
              continue;
            case TokenKind.SubstringMatch:
              this._generator.AttributeSubstring(prefix, text1, text2);
              continue;
            default:
              continue;
          }
        }
      }
      else
        break;
    }
    if (!flag)
      this._generator.AttributeExists(prefix, text1);
    this.Read(Parser.ToTokenSpec(Token.RightBracket()));
  }

  private void Class()
  {
    this.Read(Parser.ToTokenSpec(Token.Dot()));
    this._generator.Class(this.Read(Parser.ToTokenSpec(TokenKind.Ident)).Text);
  }

  private NamespacePrefix? TryNamespacePrefix()
  {
    Token token1 = Token.Pipe();
    Token? nullable = this.TryRead(Parser.TokenSpecs.Ident_Star_Pipe);
    if (!nullable.HasValue)
      return new NamespacePrefix?();
    if (nullable.Value == token1)
      return new NamespacePrefix?(NamespacePrefix.Empty);
    Token token2 = nullable.Value;
    if (this.TryRead(Parser.ToTokenSpec(token1)).HasValue)
      return new NamespacePrefix?(token2.Kind == TokenKind.Ident ? new NamespacePrefix(token2.Text) : NamespacePrefix.Any);
    this.Unread(token2);
    return new NamespacePrefix?();
  }

  private void TypeSelectorOrUniversal()
  {
    NamespacePrefix prefix = this.TryNamespacePrefix() ?? NamespacePrefix.None;
    Token token = this.Read(Parser.TokenSpecs.Ident_Star);
    if (token.Kind == TokenKind.Ident)
      this._generator.Type(prefix, token.Text);
    else
      this._generator.Universal(prefix);
  }

  private Token Peek() => this._reader.Peek();

  private Token Read(Either<TokenKind, Token> spec)
  {
    return this.TryRead(spec) ?? throw new FormatException($"Unexpected token {{{this.Peek().Kind}}} where {{{spec}}} was expected.");
  }

  private Token Read(params Either<TokenKind, Token>[] specs)
  {
    return this.TryRead(specs) ?? throw new FormatException($"Unexpected token {{{this.Peek().Kind}}} where one of [{string.Join(", ", ((IEnumerable<Either<TokenKind, Token>>) specs).Select<Either<TokenKind, Token>, string>((Func<Either<TokenKind, Token>, string>) (k => k.ToString())))}] was expected.");
  }

  private Token? TryRead(params Either<TokenKind, Token>[] specs)
  {
    foreach (Either<TokenKind, Token> spec in specs)
    {
      Token? nullable = this.TryRead(spec);
      if (nullable.HasValue)
        return nullable;
    }
    return new Token?();
  }

  private Token? TryRead(Either<TokenKind, Token> spec)
  {
    Token token = this.Peek();
    if (!spec.Fold<Token, bool>(token, (Func<Token, TokenKind, bool>) ((t, a) => a == t.Kind), (Func<Token, Token, bool>) ((t, b) => b == t)))
      return new Token?();
    this._reader.Read();
    return new Token?(token);
  }

  private void Unread(Token token) => this._reader.Unread(token);

  private static Either<TokenKind, Token> ToTokenSpec(TokenKind kind)
  {
    return Either<TokenKind, Token>.A(kind);
  }

  private static Either<TokenKind, Token> ToTokenSpec(Token token)
  {
    return Either<TokenKind, Token>.B(token);
  }

  private static class TokenSpecs
  {
    public static readonly Either<TokenKind, Token>[] Plus_Greater_Tilde_WhiteSpace = new Either<TokenKind, Token>[4]
    {
      Parser.ToTokenSpec(TokenKind.Plus),
      Parser.ToTokenSpec(TokenKind.Greater),
      Parser.ToTokenSpec(TokenKind.Tilde),
      Parser.ToTokenSpec(TokenKind.WhiteSpace)
    };
    public static readonly Either<TokenKind, Token>[] Hash_Dot_LeftBracket_Colon = new Either<TokenKind, Token>[4]
    {
      Parser.ToTokenSpec(TokenKind.Hash),
      Parser.ToTokenSpec(Token.Dot()),
      Parser.ToTokenSpec(Token.LeftBracket()),
      Parser.ToTokenSpec(Token.Colon())
    };
    public static readonly Either<TokenKind, Token>[] Equals_Includes_DashMatch_PrefixMatch_SuffixMatch_SubstringMatch = new Either<TokenKind, Token>[6]
    {
      Parser.ToTokenSpec(Token.Equals()),
      Parser.ToTokenSpec(TokenKind.Includes),
      Parser.ToTokenSpec(TokenKind.DashMatch),
      Parser.ToTokenSpec(TokenKind.PrefixMatch),
      Parser.ToTokenSpec(TokenKind.SuffixMatch),
      Parser.ToTokenSpec(TokenKind.SubstringMatch)
    };
    public static readonly Either<TokenKind, Token>[] String_Ident = new Either<TokenKind, Token>[2]
    {
      Parser.ToTokenSpec(TokenKind.String),
      Parser.ToTokenSpec(TokenKind.Ident)
    };
    public static readonly Either<TokenKind, Token>[] Ident_Star_Pipe = new Either<TokenKind, Token>[3]
    {
      Parser.ToTokenSpec(TokenKind.Ident),
      Parser.ToTokenSpec(Token.Star()),
      Parser.ToTokenSpec(Token.Pipe())
    };
    public static readonly Either<TokenKind, Token>[] Ident_Star = new Either<TokenKind, Token>[2]
    {
      Parser.ToTokenSpec(TokenKind.Ident),
      Parser.ToTokenSpec(Token.Star())
    };
  }
}
