// Decompiled with JetBrains decompiler
// Type: Global.ZennoExtensions.SyncObjects
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.ZennoExtensions;

public class SyncObjects
{
  [Obsolete("Use FileSyncObjects.ListSyncer instead.")]
  public static readonly object ListSyncer = new object();
  [Obsolete("Use FileSyncObjects.TableSyncer instead.")]
  public static readonly object TableSyncer = new object();
  public static readonly object InputSyncer = new object();
}
