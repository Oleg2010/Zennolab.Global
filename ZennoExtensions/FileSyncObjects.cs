// Decompiled with JetBrains decompiler
// Type: Global.ZennoExtensions.FileSyncObjects
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.Threads;

#nullable disable
namespace Global.ZennoExtensions;

public class FileSyncObjects
{
  public static readonly LockMgr ListSyncer = new LockMgr();
  public static readonly LockMgr TableSyncer = new LockMgr();
  public static readonly LockMgr GoogleSpreadsheetsSyncer = new LockMgr();
}
