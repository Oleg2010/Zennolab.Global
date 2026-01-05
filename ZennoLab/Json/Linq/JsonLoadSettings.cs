// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Linq.JsonLoadSettings
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.ZennoLab.Json.Linq;

public class JsonLoadSettings
{
  private CommentHandling _commentHandling;
  private LineInfoHandling _lineInfoHandling;

  public CommentHandling CommentHandling
  {
    get => this._commentHandling;
    set
    {
      this._commentHandling = value >= CommentHandling.Ignore && value <= CommentHandling.Load ? value : throw new ArgumentOutOfRangeException(nameof (value));
    }
  }

  public LineInfoHandling LineInfoHandling
  {
    get => this._lineInfoHandling;
    set
    {
      this._lineInfoHandling = value >= LineInfoHandling.Ignore && value <= LineInfoHandling.Load ? value : throw new ArgumentOutOfRangeException(nameof (value));
    }
  }
}
