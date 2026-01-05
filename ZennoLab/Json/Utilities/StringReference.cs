// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Utilities.StringReference
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.ZennoLab.Json.Utilities;

internal struct StringReference(char[] chars, int startIndex, int length)
{
  private readonly char[] _chars = chars;
  private readonly int _startIndex = startIndex;
  private readonly int _length = length;

  public char this[int i] => this._chars[i];

  public char[] Chars => this._chars;

  public int StartIndex => this._startIndex;

  public int Length => this._length;

  public override string ToString() => new string(this._chars, this._startIndex, this._length);
}
