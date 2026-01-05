// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Serialization.ErrorContext
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.ZennoLab.Json.Serialization;

public class ErrorContext
{
  internal ErrorContext(object originalObject, object member, string path, Exception error)
  {
    this.OriginalObject = originalObject;
    this.Member = member;
    this.Error = error;
    this.Path = path;
  }

  internal bool Traced { get; set; }

  public Exception Error { get; private set; }

  public object OriginalObject { get; private set; }

  public object Member { get; private set; }

  public string Path { get; private set; }

  public bool Handled { get; set; }
}
