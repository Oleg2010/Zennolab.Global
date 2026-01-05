// Decompiled with JetBrains decompiler
// Type: Global.WinApi.Printf
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

#nullable disable
namespace Global.WinApi;

public static class Printf
{
  public static string sprintf(string format, params object[] args)
  {
    if (format == null)
      throw new ArgumentNullException(nameof (format));
    try
    {
      Printf.FormatObject formatObject = new Printf.FormatObject(format);
      formatObject.SetArgs(args);
      return formatObject.ToString();
    }
    catch (InvalidOperationException ex)
    {
      throw new ArgumentException("Error in format string or arguments, see inner exception for details", (Exception) ex);
    }
  }

  public static void printf(string format, params object[] args)
  {
    if (format == null)
      throw new ArgumentNullException(nameof (format));
    Console.Write(Printf.sprintf(format, args));
  }

  public static void fprintf(TextWriter writer, string format, params object[] args)
  {
    if (format == null)
      throw new ArgumentNullException(nameof (format));
    if (writer == null)
      throw new ArgumentNullException(nameof (writer));
    writer.Write(Printf.sprintf(format, args));
  }

  public class FormatObject
  {
    public const int DefaultPrecision = 6;
    private List<object> args = new List<object>();
    private int argCount;
    private Printf.FormatObject.FormatStringPart[] parts;
    private string[] staticParts;
    private string finalString;
    private Dictionary<char, Printf.FormatObject.Formatter> formatters = new Dictionary<char, Printf.FormatObject.Formatter>();

    public FormatObject(string format)
      : this(format, true)
    {
    }

    public FormatObject(string format, bool useDefaultFormatters)
    {
      List<Printf.FormatObject.FormatStringPart> formatStringPartList = new List<Printf.FormatObject.FormatStringPart>();
      List<string> stringList = new List<string>();
      StringBuilder stringBuilder1 = new StringBuilder();
      Printf.FormatObject.ParseMode parseMode = Printf.FormatObject.ParseMode.Static;
      Printf.FormatObject.FormatStringPart formatStringPart = (Printf.FormatObject.FormatStringPart) null;
      Printf.FormatObject.FormatStep formatStep1 = Printf.FormatObject.FormatStep.Flags;
      StringBuilder stringBuilder2 = (StringBuilder) null;
      for (int index = 0; index < format.Length; ++index)
      {
        char ch = format[index];
        Printf.FormatObject.FormatStep formatStep2;
        if (parseMode == Printf.FormatObject.ParseMode.Static)
        {
          if (ch == '%')
          {
            parseMode = Printf.FormatObject.ParseMode.Format;
            formatStep1 = Printf.FormatObject.FormatStep.Flags;
          }
          else
            stringBuilder1.Append(ch);
        }
        else
        {
          switch (formatStep1)
          {
            case Printf.FormatObject.FormatStep.Flags:
              if (ch == '%')
              {
                stringBuilder1.Append('%');
                parseMode = Printf.FormatObject.ParseMode.Static;
                continue;
              }
              if (formatStringPart == null)
                formatStringPart = new Printf.FormatObject.FormatStringPart();
              switch (ch)
              {
                case ' ':
                  formatStringPart.BlankIfPlus = true;
                  continue;
                case '#':
                  formatStringPart.HashMark = true;
                  continue;
                case '+':
                  formatStringPart.ForcePlus = true;
                  continue;
                case '-':
                  formatStringPart.LeftAlign = true;
                  continue;
                case '0':
                  formatStringPart.PadWithZero = true;
                  continue;
                default:
                  formatStep1 = Printf.FormatObject.FormatStep.Width;
                  goto label_18;
              }
            case Printf.FormatObject.FormatStep.Width:
label_18:
              if (stringBuilder2 != null)
              {
                if (ch >= '0' && ch <= '9')
                {
                  stringBuilder2.Append(ch);
                  continue;
                }
                formatStringPart.width = int.Parse(stringBuilder2.ToString());
                stringBuilder2 = (StringBuilder) null;
                formatStep2 = Printf.FormatObject.FormatStep.PrecisionStart;
                goto case Printf.FormatObject.FormatStep.PrecisionStart;
              }
              switch (ch)
              {
                case '*':
                  formatStringPart.width = -1;
                  ++this.argCount;
                  continue;
                case '0':
                case '1':
                case '2':
                case '3':
                case '4':
                case '5':
                case '6':
                case '7':
                case '8':
                case '9':
                  stringBuilder2 = new StringBuilder();
                  stringBuilder2.Append(ch);
                  continue;
                default:
                  formatStep2 = Printf.FormatObject.FormatStep.PrecisionStart;
                  goto label_26;
              }
            case Printf.FormatObject.FormatStep.PrecisionStart:
label_26:
              if (ch != '.')
              {
                formatStep2 = Printf.FormatObject.FormatStep.Length;
                goto case Printf.FormatObject.FormatStep.Length;
              }
              formatStep1 = Printf.FormatObject.FormatStep.Precision;
              continue;
            case Printf.FormatObject.FormatStep.Precision:
              if (stringBuilder2 != null)
              {
                if (ch >= '0' && ch <= '9')
                {
                  stringBuilder2.Append(ch);
                  continue;
                }
                formatStringPart.precision = new int?(int.Parse(stringBuilder2.ToString()));
                stringBuilder2 = (StringBuilder) null;
                formatStep2 = Printf.FormatObject.FormatStep.Length;
                goto case Printf.FormatObject.FormatStep.Length;
              }
              switch (ch)
              {
                case '*':
                  formatStringPart.precision = new int?(-1);
                  ++this.argCount;
                  continue;
                case '0':
                case '1':
                case '2':
                case '3':
                case '4':
                case '5':
                case '6':
                case '7':
                case '8':
                case '9':
                  stringBuilder2 = new StringBuilder();
                  stringBuilder2.Append(ch);
                  continue;
                default:
                  formatStringPart.precision = new int?(0);
                  formatStep2 = Printf.FormatObject.FormatStep.Length;
                  goto label_37;
              }
            case Printf.FormatObject.FormatStep.Length:
label_37:
              if ("hlL".IndexOf(ch) != -1)
              {
                formatStringPart.length = ch;
                formatStep1 = Printf.FormatObject.FormatStep.Specifier;
                continue;
              }
              formatStep1 = Printf.FormatObject.FormatStep.Specifier;
              goto case Printf.FormatObject.FormatStep.Specifier;
            case Printf.FormatObject.FormatStep.Specifier:
              ++this.argCount;
              formatStringPart.specifier = ch;
              stringList.Add(stringBuilder1.ToString());
              stringBuilder1 = new StringBuilder();
              formatStringPartList.Add(formatStringPart);
              formatStringPart = (Printf.FormatObject.FormatStringPart) null;
              parseMode = Printf.FormatObject.ParseMode.Static;
              continue;
            default:
              continue;
          }
        }
      }
      if (parseMode == Printf.FormatObject.ParseMode.Format)
        throw new ArgumentException("Invalid format string", nameof (format));
      stringList.Add(stringBuilder1.ToString());
      this.parts = formatStringPartList.ToArray();
      this.staticParts = stringList.ToArray();
      if (!useDefaultFormatters)
        return;
      this.LoadDefaultFormatters();
    }

    public void SetArgs(params object[] objs)
    {
      for (int index = 0; index < objs.Length; ++index)
        this.args.Add(objs[index]);
      this.finalString = (string) null;
    }

    public void AddFormatter(char specifier, Printf.FormatObject.Formatter formatter)
    {
      this.formatters.Add(specifier, formatter);
    }

    private void DoFormat()
    {
      try
      {
        if (this.argCount > this.args.Count)
          throw new InvalidOperationException($"Expected argument count: {this.argCount}, provided: {this.args.Count}");
        StringBuilder stringBuilder = new StringBuilder();
        int index1 = 0;
        int index2 = 0;
        while (index1 < this.parts.Length)
        {
          stringBuilder.Append(this.staticParts[index1]);
          Printf.FormatObject.FormatStringPart part = this.parts[index2];
          if (part.width == -1)
          {
            part.width = (int) this.args[index2];
            ++index2;
          }
          if (part.precision.GetValueOrDefault() == -1)
          {
            part.width = (int) this.args[index2];
            ++index2;
          }
          Printf.FormatObject.FormatResult formatResult = this.formatters[part.specifier](part, this.args[index2]);
          int count = part.width - formatResult.Result.Length - formatResult.Sign.Length;
          if (count > 0 && !part.LeftAlign)
          {
            if (part.PadWithZero)
            {
              stringBuilder.Append(formatResult.Sign);
              stringBuilder.Append(new string('0', count));
            }
            else
            {
              stringBuilder.Append(new string(' ', count));
              stringBuilder.Append(formatResult.Sign);
            }
          }
          else
            stringBuilder.Append(formatResult.Sign);
          stringBuilder.Append(formatResult.Result);
          if (count > 0 && part.LeftAlign)
            stringBuilder.Append(new string(' ', count));
          ++index1;
          ++index2;
        }
        stringBuilder.Append(this.staticParts[this.staticParts.Length - 1]);
        this.finalString = stringBuilder.ToString();
      }
      catch (KeyNotFoundException ex)
      {
        throw new InvalidOperationException("Invalid specifier in format string", (Exception) ex);
      }
    }

    public override string ToString()
    {
      if (this.finalString == null)
        this.DoFormat();
      return this.finalString;
    }

    private string IntPrecision(string str, Printf.FormatObject.FormatStringPart part)
    {
      int? precision;
      if (str.Equals("0"))
      {
        precision = part.precision;
        int num = 0;
        if (precision.GetValueOrDefault() == num & precision.HasValue)
          return "";
      }
      int length = str.Length;
      precision = part.precision;
      int valueOrDefault = precision.GetValueOrDefault();
      return length < valueOrDefault & precision.HasValue ? new string('0', (part.precision ?? 1) - str.Length) + str : str;
    }

    private void LoadDefaultFormatters()
    {
      NumberFormatInfo format = new NumberFormatInfo();
      format.NumberDecimalSeparator = ".";
      this.AddFormatter('c', (Printf.FormatObject.Formatter) ((part, arg) => (Printf.FormatObject.FormatResult) ((char) arg).ToString()));
      Printf.FormatObject.Formatter formatter1 = (Printf.FormatObject.Formatter) ((part, arg) =>
      {
        long num = Convert.ToInt64(arg);
        string str = "";
        if (num >= 0L)
        {
          if (part.ForcePlus)
            str = "+";
          else if (part.BlankIfPlus)
            str = " ";
        }
        else
        {
          num = -num;
          str = "-";
        }
        return new Printf.FormatObject.FormatResult()
        {
          Result = this.IntPrecision(num.ToString(), part),
          Sign = str
        };
      });
      this.AddFormatter('i', formatter1);
      this.AddFormatter('d', formatter1);
      this.AddFormatter('u', (Printf.FormatObject.Formatter) ((part, arg) =>
      {
        ulong uint64 = Convert.ToUInt64(arg);
        string str = "";
        if (uint64 >= 0UL)
        {
          if (part.ForcePlus)
            str = "+";
          else if (part.BlankIfPlus)
            str = " ";
        }
        return new Printf.FormatObject.FormatResult()
        {
          Result = this.IntPrecision(uint64.ToString(), part),
          Sign = str
        };
      }));
      Printf.FormatObject.Formatter formatter2 = (Printf.FormatObject.Formatter) ((part, arg) =>
      {
        double d = Convert.ToDouble(arg);
        string str1 = "";
        if (d >= 0.0 || double.IsNaN(d))
        {
          if (part.ForcePlus)
            str1 = "+";
          else if (part.BlankIfPlus)
            str1 = " ";
        }
        else
        {
          d = -d;
          str1 = "-";
        }
        string str2 = d.ToString($"0.{new string('0', part.precision ?? 6)}{part.specifier.ToString()}+000", (IFormatProvider) format);
        if (part.HashMark && !str2.Contains(format.NumberDecimalSeparator))
          str2 = string.Join(format.NumberDecimalSeparator + part.specifier.ToString(), str2.Split(part.specifier));
        return new Printf.FormatObject.FormatResult()
        {
          Result = str2,
          Sign = str1
        };
      });
      this.AddFormatter('e', formatter2);
      this.AddFormatter('E', formatter2);
      this.AddFormatter('f', (Printf.FormatObject.Formatter) ((part, arg) =>
      {
        double num = Convert.ToDouble(arg);
        string str3 = "";
        if (num >= 0.0)
        {
          if (part.ForcePlus)
            str3 = "+";
          else if (part.BlankIfPlus)
            str3 = " ";
        }
        else
        {
          num = -num;
          str3 = "-";
        }
        format.NumberDecimalDigits = part.precision ?? 6;
        string str4 = num.ToString("f", (IFormatProvider) format);
        if (part.HashMark && !str4.Contains(format.NumberDecimalSeparator))
          str4 += format.NumberDecimalSeparator;
        return new Printf.FormatObject.FormatResult()
        {
          Result = str4,
          Sign = str3
        };
      }));
      Printf.FormatObject.Formatter formatter3 = (Printf.FormatObject.Formatter) ((part, arg) =>
      {
        double num = Convert.ToDouble(arg);
        string str5 = "";
        if (num >= 0.0)
        {
          if (part.ForcePlus)
            str5 = "+";
          else if (part.BlankIfPlus)
            str5 = " ";
        }
        else
        {
          num = -num;
          str5 = "-";
        }
        format.NumberDecimalDigits = part.precision ?? 6;
        string str6 = num.ToString(part.specifier.ToString() + part.precision.ToString(), (IFormatProvider) format);
        return new Printf.FormatObject.FormatResult()
        {
          Result = str6,
          Sign = str5
        };
      });
      this.AddFormatter('g', formatter3);
      this.AddFormatter('G', formatter3);
      this.AddFormatter('o', (Printf.FormatObject.Formatter) ((part, arg) =>
      {
        string str = this.IntPrecision(Convert.ToString(Convert.ToInt64(arg), 8), part);
        return part.HashMark ? (Printf.FormatObject.FormatResult) ("0" + str) : (Printf.FormatObject.FormatResult) str;
      }));
      Printf.FormatObject.Formatter formatter4 = (Printf.FormatObject.Formatter) ((part, arg) =>
      {
        string str;
        if (part.length == 'h')
        {
          short int16 = Convert.ToInt16(arg);
          str = string.Format(part.specifier == 'x' ? "{0:x}" : "{0:X}", (object) int16);
        }
        else if (part.length == 'l')
        {
          long int64 = Convert.ToInt64(arg);
          str = string.Format(part.specifier == 'x' ? "{0:x}" : "{0:X}", (object) int64);
        }
        else
        {
          int int32 = Convert.ToInt32(arg);
          str = string.Format(part.specifier == 'x' ? "{0:x}" : "{0:X}", (object) int32);
        }
        return new Printf.FormatObject.FormatResult()
        {
          Result = this.IntPrecision(str, part),
          Sign = part.HashMark ? "0" + part.specifier.ToString() : ""
        };
      });
      this.AddFormatter('x', formatter4);
      this.AddFormatter('X', formatter4);
      this.AddFormatter('s', (Printf.FormatObject.Formatter) ((part, arg) => part.precision.HasValue ? (Printf.FormatObject.FormatResult) arg.ToString().Remove(part.precision.Value) : (Printf.FormatObject.FormatResult) arg.ToString()));
      this.AddFormatter('p', (Printf.FormatObject.Formatter) ((part, arg) => (Printf.FormatObject.FormatResult) arg.GetHashCode().ToString()));
      this.AddFormatter('n', (Printf.FormatObject.Formatter) ((part, arg) =>
      {
        throw new NotSupportedException("Getting the number of characters is not supported");
      }));
    }

    public class FormatStringPart
    {
      public int width;
      public int? precision;
      public char length;
      public char specifier;
      public bool LeftAlign;
      public bool ForcePlus;
      public bool BlankIfPlus;
      public bool HashMark;
      public bool PadWithZero;
    }

    private enum ParseMode
    {
      Static,
      Format,
    }

    private enum FormatStep
    {
      Flags,
      Width,
      PrecisionStart,
      Precision,
      Length,
      Specifier,
    }

    public delegate Printf.FormatObject.FormatResult Formatter(
      Printf.FormatObject.FormatStringPart part,
      object arg);

    public struct FormatResult
    {
      public string Sign { get; set; }

      public string Result { get; set; }

      public static implicit operator Printf.FormatObject.FormatResult(string s)
      {
        return new Printf.FormatObject.FormatResult()
        {
          Sign = "",
          Result = s
        };
      }
    }
  }
}
