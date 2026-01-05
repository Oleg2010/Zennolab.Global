// Decompiled with JetBrains decompiler
// Type: Global.FileSystem.FileWatcherFactory
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Concurrent;
using System.IO;

#nullable disable
namespace Global.FileSystem;

public static class FileWatcherFactory
{
  private static readonly ConcurrentDictionary<string, FileWatcher> _watchers = new ConcurrentDictionary<string, FileWatcher>();

  static FileWatcherFactory()
  {
    FileWatcher.WatcherError += new Action<string>(FileWatcherFactory.FileWatcher_DirectoryDeleted);
    FileWatcher.DirectoryDeleted += new Action<string>(FileWatcherFactory.FileWatcher_DirectoryDeleted);
    FileWatcher.DirectoryMoved += new Action<string, string>(FileWatcherFactory.FileWatcher_DirectoryMoved);
  }

  public static FileWatcher Get(string path)
  {
    path = Path.GetFullPath(path.TrimEnd('\\'));
    return FileWatcherFactory._watchers.GetOrAdd(path, (Func<string, FileWatcher>) (p => new FileWatcher(p)));
  }

  private static void FileWatcher_DirectoryMoved(string oldPath, string newPath)
  {
    FileWatcher fileWatcher;
    if (!FileWatcherFactory._watchers.TryRemove(oldPath, out fileWatcher) || fileWatcher == null || Directory.Exists(newPath) && FileWatcherFactory._watchers.TryAdd(newPath, fileWatcher))
      return;
    fileWatcher.Dispose();
  }

  private static void FileWatcher_DirectoryDeleted(string path)
  {
    FileWatcher fileWatcher;
    if (!FileWatcherFactory._watchers.TryRemove(path, out fileWatcher) || fileWatcher == null)
      return;
    // ISSUE: explicit non-virtual call
    __nonvirtual (fileWatcher.Dispose());
  }
}
