// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Utilities.StringReferenceExtensions
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.ZennoLab.Json.Utilities;

internal static class StringReferenceExtensions
{
  public static int IndexOf(this StringReference s, char c, int startIndex, int length)
  {
    int num = Array.IndexOf<char>(s.Chars, c, s.StartIndex + startIndex, length);
    return num == -1 ? -1 : num - s.StartIndex;
  }

  public static bool StartsWith(this StringReference s, string text)
  {
    if (text.Length > s.Length)
      return false;
    char[] chars = s.Chars;
    for (int index = 0; index < text.Length; ++index)
    {
      if ((int) text[index] != (int) chars[index + s.StartIndex])
        return false;
    }
    return true;
  }

  public static bool EndsWith(this StringReference s, string text)
  {
    if (text.Length > s.Length)
      return false;
    char[] chars = s.Chars;
    int num = s.StartIndex + s.Length - text.Length;
    for (int index = 0; index < text.Length; ++index)
    {
      if ((int) text[index] != (int) chars[index + num])
        return false;
    }
    return true;
  }
}
