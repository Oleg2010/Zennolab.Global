// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Linq.JsonMergeSettings
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.ZennoLab.Json.Linq;

public class JsonMergeSettings
{
  private MergeArrayHandling _mergeArrayHandling;
  private MergeNullValueHandling _mergeNullValueHandling;

  public MergeArrayHandling MergeArrayHandling
  {
    get => this._mergeArrayHandling;
    set
    {
      this._mergeArrayHandling = value >= MergeArrayHandling.Concat && value <= MergeArrayHandling.Merge ? value : throw new ArgumentOutOfRangeException(nameof (value));
    }
  }

  public MergeNullValueHandling MergeNullValueHandling
  {
    get => this._mergeNullValueHandling;
    set
    {
      this._mergeNullValueHandling = value >= MergeNullValueHandling.Ignore && value <= MergeNullValueHandling.Merge ? value : throw new ArgumentOutOfRangeException(nameof (value));
    }
  }
}
