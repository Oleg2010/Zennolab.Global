// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.Fizzler.Tokener
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;

#nullable disable
namespace Global.Zennolab.Fizzler;

public static class Tokener
{
  public static IEnumerable<Token> Tokenize(TextReader reader)
  {
    return reader != null ? Tokener.Tokenize(reader.ReadToEnd()) : throw new ArgumentNullException(nameof (reader));
  }

  public static IEnumerable<Token> Tokenize(string input)
  {
    Tokener.Reader reader = new Tokener.Reader(input ?? string.Empty);
    StringBuilder sb = (StringBuilder) null;
    while (true)
    {
      char? nullable1 = reader.Read();
      if (nullable1.HasValue)
      {
        char valueOrDefault = nullable1.GetValueOrDefault();
        if (valueOrDefault == '-' || Tokener.IsNmStart(valueOrDefault))
        {
          reader.Mark();
          if (valueOrDefault == '-')
          {
            nullable1 = reader.Read();
            if (!nullable1.HasValue || !Tokener.IsNmStart(nullable1.GetValueOrDefault()))
              break;
          }
          char? nullable2 = reader.Read();
          while (nullable2.HasValue && Tokener.IsNmChar(nullable2.GetValueOrDefault()))
            nullable2 = reader.Read();
          nullable1 = nullable2;
          int? nullable3 = nullable1.HasValue ? new int?((int) nullable1.GetValueOrDefault()) : new int?();
          int num = 40;
          if (nullable3.GetValueOrDefault() == num & nullable3.HasValue)
            yield return Token.Function(reader.Marked());
          else
            yield return Token.Ident(reader.MarkedWithUnread());
        }
        else if (Tokener.IsDigit(valueOrDefault))
        {
          reader.Mark();
          do
          {
            nullable1 = reader.Read();
          }
          while (nullable1.HasValue && Tokener.IsDigit(nullable1.GetValueOrDefault()));
          yield return Token.Integer(reader.MarkedWithUnread());
        }
        else if (Tokener.IsS(valueOrDefault))
        {
          string whiteSpace = Tokener.ParseWhiteSpace(reader);
          nullable1 = reader.Read();
          if (nullable1.HasValue)
          {
            switch (nullable1.GetValueOrDefault())
            {
              case '+':
                yield return Token.Plus();
                continue;
              case ',':
                yield return Token.Comma();
                continue;
              case '>':
                yield return Token.Greater();
                continue;
              case '~':
                yield return Token.Tilde();
                continue;
            }
          }
          reader.Unread();
          yield return Token.WhiteSpace(whiteSpace);
        }
        else
        {
          switch (valueOrDefault)
          {
            case '"':
            case '\'':
              yield return Tokener.ParseString(reader, valueOrDefault, ref sb);
              continue;
            case '#':
              yield return Token.Hash(Tokener.ParseHash(reader));
              continue;
            case '$':
            case '^':
              nullable1 = reader.Read();
              int? nullable4 = nullable1.HasValue ? new int?((int) nullable1.GetValueOrDefault()) : new int?();
              int num1 = 61;
              if (nullable4.GetValueOrDefault() == num1 & nullable4.HasValue)
              {
                switch (valueOrDefault)
                {
                  case '$':
                    yield return Token.SuffixMatch();
                    continue;
                  case '^':
                    yield return Token.PrefixMatch();
                    continue;
                  default:
                    continue;
                }
              }
              else
                goto label_33;
            case ')':
              yield return Token.RightParenthesis();
              continue;
            case '*':
            case '|':
            case '~':
              nullable1 = reader.Read();
              int? nullable5 = nullable1.HasValue ? new int?((int) nullable1.GetValueOrDefault()) : new int?();
              int num2 = 61;
              if (nullable5.GetValueOrDefault() == num2 & nullable5.HasValue)
              {
                Token token;
                switch (valueOrDefault)
                {
                  case '*':
                    token = Token.SubstringMatch();
                    break;
                  case '|':
                    token = Token.DashMatch();
                    break;
                  default:
                    token = Token.Includes();
                    break;
                }
                yield return token;
                continue;
              }
              reader.Unread();
              yield return valueOrDefault == '*' || valueOrDefault == '|' ? Token.Char(valueOrDefault) : Token.Tilde();
              continue;
            case '+':
              yield return Token.Plus();
              continue;
            case ',':
              yield return Token.Comma();
              continue;
            case '.':
              yield return Token.Dot();
              continue;
            case ':':
              yield return Token.Colon();
              continue;
            case '=':
              yield return Token.Equals();
              continue;
            case '>':
              yield return Token.Greater();
              continue;
            case '[':
              yield return Token.LeftBracket();
              continue;
            case ']':
              yield return Token.RightBracket();
              continue;
            default:
              goto label_48;
          }
        }
      }
      else
        goto label_49;
    }
    throw new FormatException($"Invalid identifier at position {reader.Position}.");
label_33:
    throw new FormatException($"Invalid character at position {reader.Position}.");
label_48:
    throw new FormatException($"Invalid character at position {reader.Position}.");
label_49:
    yield return Token.Eoi();
  }

  private static string ParseWhiteSpace(Tokener.Reader reader)
  {
    reader.Mark();
    char? nullable;
    do
    {
      nullable = reader.Read();
    }
    while (nullable.HasValue && Tokener.IsS(nullable.GetValueOrDefault()));
    return reader.MarkedWithUnread();
  }

  private static string ParseHash(Tokener.Reader reader)
  {
    reader.MarkFromNext();
    char? nullable;
    do
    {
      nullable = reader.Read();
    }
    while (nullable.HasValue && Tokener.IsNmChar(nullable.GetValueOrDefault()));
    string str = reader.MarkedWithUnread();
    return str.Length != 0 ? str : throw new FormatException($"Invalid hash at position {reader.Position}.");
  }

  private static Token ParseString(Tokener.Reader reader, char quote, ref StringBuilder sb)
  {
    int position = reader.Position;
    reader.MarkFromNext();
    sb?.Clear();
    bool flag = false;
    while (!flag)
    {
      char ch = reader.Read() ?? throw new FormatException($"Unterminated string at position {position}.");
      if ((int) ch == (int) quote)
        flag = true;
      else if (ch == '\\')
      {
        char? nullable1 = reader.Read();
        char? nullable2 = nullable1;
        int? nullable3 = nullable2.HasValue ? new int?((int) nullable2.GetValueOrDefault()) : new int?();
        int num1 = (int) quote;
        if (!(nullable3.GetValueOrDefault() == num1 & nullable3.HasValue))
        {
          nullable2 = nullable1;
          int? nullable4 = nullable2.HasValue ? new int?((int) nullable2.GetValueOrDefault()) : new int?();
          int num2 = 92;
          if (!(nullable4.GetValueOrDefault() == num2 & nullable4.HasValue))
            throw new FormatException($"Invalid escape sequence at position {reader.Position} in a string at position {position}.");
        }
        if (sb == null)
          sb = new StringBuilder();
        sb.Append(reader.MarkedExceptLast());
        reader.Mark();
      }
    }
    string text = reader.Marked();
    if (sb != null)
      text = sb.Append(text).ToString();
    return Token.String(text);
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static bool IsDigit(char ch) => ch >= '0' && ch <= '9';

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static bool IsS(char ch)
  {
    return ch == ' ' || ch == '\t' || ch == '\r' || ch == '\n' || ch == '\f';
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static bool IsNmStart(char ch)
  {
    if (ch == '_' || ch >= 'a' && ch <= 'z')
      return true;
    return ch >= 'A' && ch <= 'Z';
  }

  [MethodImpl(MethodImplOptions.AggressiveInlining)]
  private static bool IsNmChar(char ch)
  {
    if (Tokener.IsNmStart(ch) || ch == '-')
      return true;
    return ch >= '0' && ch <= '9';
  }

  private sealed class Reader
  {
    private readonly string _input;
    private int _index = -1;
    private int _start = -1;

    public Reader(string input) => this._input = input;

    public int Position => this._index + 1;

    public void Mark() => this._start = this._index;

    public void MarkFromNext() => this._start = this._index + 1;

    public string Marked() => this.Marked(0);

    public string MarkedExceptLast() => this.Marked(-1);

    private string Marked(int trim)
    {
      int start = this._start;
      int length = Math.Min(this._input.Length, this._index + trim) - start;
      return length <= 0 ? string.Empty : this._input.Substring(start, length);
    }

    public char? Read()
    {
      string input = this._input;
      int index = this._index = this.Position >= input.Length ? input.Length : this._index + 1;
      return index < 0 || index >= input.Length ? new char?() : new char?(input[index]);
    }

    public void Unread() => this._index = Math.Max(-1, this._index - 1);

    public string MarkedWithUnread()
    {
      string str = this.Marked();
      this.Unread();
      return str;
    }
  }
}
