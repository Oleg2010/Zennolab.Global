// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.HtmlAgilityPack.HtmlParseError
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.Zennolab.HtmlAgilityPack;

public class HtmlParseError
{
  private HtmlParseErrorCode _code;
  private int _line;
  private int _linePosition;
  private string _reason;
  private string _sourceText;
  private int _streamPosition;

  internal HtmlParseError(
    HtmlParseErrorCode code,
    int line,
    int linePosition,
    int streamPosition,
    string sourceText,
    string reason)
  {
    this._code = code;
    this._line = line;
    this._linePosition = linePosition;
    this._streamPosition = streamPosition;
    this._sourceText = sourceText;
    this._reason = reason;
  }

  public HtmlParseErrorCode Code => this._code;

  public int Line => this._line;

  public int LinePosition => this._linePosition;

  public string Reason => this._reason;

  public string SourceText => this._sourceText;

  public int StreamPosition => this._streamPosition;
}
