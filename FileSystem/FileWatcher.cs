// Decompiled with JetBrains decompiler
// Type: Global.FileSystem.FileWatcher
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using NLog;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

#nullable disable
namespace Global.FileSystem;

public class FileWatcher : IDisposable
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  private FileSystemWatcher _fsWatcher;
  private FileSystemWatcher _fsDirWatcher;
  private string _path;
  private readonly ConcurrentDictionary<string, SortedSet<int>> _files = new ConcurrentDictionary<string, SortedSet<int>>();
  private readonly ConcurrentDictionary<string, SortedSet<int>> _pseudoFiles = new ConcurrentDictionary<string, SortedSet<int>>();
  private static readonly Regex _regex = new Regex("\\(\\d+\\)$");

  public static event Action<string> WatcherError;

  protected virtual void InvokeWatcherError(string path)
  {
    Action<string> watcherError = FileWatcher.WatcherError;
    if (watcherError == null)
      return;
    watcherError(path);
  }

  public static event Action<string> DirectoryDeleted;

  protected virtual void InvokeDirectoryDeleted(string path)
  {
    Action<string> directoryDeleted = FileWatcher.DirectoryDeleted;
    if (directoryDeleted == null)
      return;
    directoryDeleted(path);
  }

  public static event Action<string, string> DirectoryMoved;

  protected virtual void InvokeDirectoryMoved(string oldPath, string newPath)
  {
    Action<string, string> directoryMoved = FileWatcher.DirectoryMoved;
    if (directoryMoved == null)
      return;
    directoryMoved(oldPath, newPath);
  }

  public event Action<FileSystemEventArgs> FilesChanged;

  protected virtual void InvokeFilesChanged(FileSystemEventArgs args)
  {
    Action<FileSystemEventArgs> filesChanged = this.FilesChanged;
    if (filesChanged == null)
      return;
    filesChanged(args);
  }

  public FileWatcher(string path)
  {
    string path1 = this._path = Path.GetFullPath(path.TrimEnd('\\'));
    this._fsWatcher = !string.IsNullOrWhiteSpace(path1) ? new FileSystemWatcher()
    {
      Path = path1,
      NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite
    } : throw new ArgumentException($"Error in FileWatcher. Wrong path \"{path}\".");
    this._fsWatcher.Changed += new FileSystemEventHandler(this.OnChanged);
    this._fsWatcher.Created += new FileSystemEventHandler(this.OnChanged);
    this._fsWatcher.Deleted += new FileSystemEventHandler(this.OnChanged);
    this._fsWatcher.Renamed += new RenamedEventHandler(this.OnRenamed);
    this._fsWatcher.Error += new ErrorEventHandler(this.OnError);
    this._fsWatcher.IncludeSubdirectories = false;
    this._fsWatcher.EnableRaisingEvents = true;
    foreach (string enumerateFile in Directory.EnumerateFiles(path1))
      this.ProcessFile(Path.GetFileName(enumerateFile));
    string fullName = new DirectoryInfo(path1).Parent?.FullName;
    if (string.IsNullOrWhiteSpace(fullName) || !Directory.Exists(fullName))
      return;
    this._fsDirWatcher = new FileSystemWatcher()
    {
      Path = fullName,
      NotifyFilter = NotifyFilters.DirectoryName | NotifyFilters.LastWrite
    };
    this._fsDirWatcher.Deleted += new FileSystemEventHandler(this.OnDirDeleted);
    this._fsDirWatcher.Renamed += new RenamedEventHandler(this.OnDirRenamed);
    this._fsDirWatcher.Error += new ErrorEventHandler(this.OnError);
    this._fsDirWatcher.IncludeSubdirectories = false;
    this._fsDirWatcher.EnableRaisingEvents = true;
  }

  private void OnDirRenamed(object sender, RenamedEventArgs e)
  {
    try
    {
      string fullPath1 = Path.GetFullPath(e.OldFullPath.TrimEnd('\\'));
      string fullPath2 = Path.GetFullPath(e.FullPath.TrimEnd('\\'));
      if (!string.Equals(this._path, fullPath1, StringComparison.InvariantCultureIgnoreCase))
        return;
      if (this.TrySetPath(fullPath2))
      {
        this.InvokeDirectoryMoved(fullPath1, fullPath2);
      }
      else
      {
        this.StopWatching();
        this.InvokeDirectoryDeleted(fullPath1);
      }
    }
    catch (Exception ex)
    {
      FileWatcher._log.Debug(ex, "Error in FileWatcher.OnDirRenamed");
    }
  }

  private void OnDirDeleted(object sender, FileSystemEventArgs e)
  {
    try
    {
      if (e.ChangeType != WatcherChangeTypes.Deleted)
        return;
      string fullPath = Path.GetFullPath(e.FullPath.TrimEnd('\\'));
      if (!string.Equals(this._path, fullPath, StringComparison.InvariantCultureIgnoreCase))
        return;
      this.StopWatching();
      this.InvokeDirectoryDeleted(fullPath);
    }
    catch (Exception ex)
    {
      FileWatcher._log.Debug(ex, "Error in FileWatcher.OnDirDeleted");
    }
  }

  public string GetFileName(string path)
  {
    try
    {
      path = Path.GetFileName(path);
      string lowerInvariant = path.ToLowerInvariant();
      SortedSet<int> orAdd1 = this._files.GetOrAdd(lowerInvariant, (Func<string, SortedSet<int>>) (p => new SortedSet<int>()));
      SortedSet<int> orAdd2 = this._pseudoFiles.GetOrAdd(lowerInvariant, (Func<string, SortedSet<int>>) (p => new SortedSet<int>()));
      int num;
      lock (orAdd1)
      {
        num = orAdd1.Count != 0 || orAdd2.Count != 0 ? Math.Max(orAdd1.Max, orAdd2.Max) + 1 : 0;
        orAdd2.Add(num);
      }
      if (num == 0)
        return path;
      string withoutExtension = Path.GetFileNameWithoutExtension(path);
      string extension = Path.GetExtension(path);
      return $"{withoutExtension}({num.ToString()}){extension}";
    }
    catch (Exception ex)
    {
      FileWatcher._log.Debug(ex, "Error in FileWatcher.GetFileName");
    }
    return path;
  }

  private void OnError(object sender, ErrorEventArgs e)
  {
    try
    {
      this.StopWatching();
      this.InvokeWatcherError(this._path);
    }
    catch (Exception ex)
    {
      FileWatcher._log.Debug(ex, "Error in FileWatcher.OnError");
    }
  }

  private void OnChanged(object source, FileSystemEventArgs e)
  {
    try
    {
      if (!string.IsNullOrWhiteSpace(e.Name))
      {
        if (e.ChangeType == WatcherChangeTypes.Deleted)
          this.RemoveFile(e.Name);
        else
          this.ProcessFile(e.Name);
      }
      this.InvokeFilesChanged(e);
    }
    catch (Exception ex)
    {
      FileWatcher._log.Debug(ex, "Error in FileWatcher.OnChanged");
    }
  }

  private void OnRenamed(object source, RenamedEventArgs e)
  {
    try
    {
      if (!string.IsNullOrWhiteSpace(e.Name))
        this.ProcessFile(e.Name);
      if (string.IsNullOrWhiteSpace(e.OldName))
        return;
      this.RemoveFile(e.OldName);
    }
    catch (Exception ex)
    {
      FileWatcher._log.Debug(ex, "Error in FileWatcher.OnRenamed");
    }
  }

  private bool TrySetPath(string path)
  {
    try
    {
      if (!Directory.Exists(path))
        return false;
      this._path = Path.GetFullPath(path.TrimEnd('\\'));
      if (this._fsWatcher != null)
        this._fsWatcher.Path = this._path;
      string fullName = new DirectoryInfo(this._path).Parent?.FullName;
      if (!string.IsNullOrWhiteSpace(fullName) && Directory.Exists(fullName) && this._fsDirWatcher != null)
        this._fsDirWatcher.Path = fullName;
      return true;
    }
    catch
    {
    }
    return false;
  }

  private void StopWatching()
  {
    try
    {
      if (this._fsWatcher != null)
        this._fsWatcher.EnableRaisingEvents = false;
      if (this._fsDirWatcher == null)
        return;
      this._fsDirWatcher.EnableRaisingEvents = false;
    }
    catch
    {
    }
  }

  private void ProcessFile(string path)
  {
    try
    {
      string withoutExtension = Path.GetFileNameWithoutExtension(path);
      string extension = Path.GetExtension(path);
      Match match = FileWatcher._regex.Match(withoutExtension);
      int result = 0;
      if (match.Success)
      {
        path = withoutExtension.Substring(0, match.Index) + extension;
        int.TryParse(match.Value.Substring(1, match.Value.Length - 2), out result);
      }
      path = Path.GetFileName(path).ToLowerInvariant();
      SortedSet<int> orAdd1 = this._files.GetOrAdd(path, (Func<string, SortedSet<int>>) (p => new SortedSet<int>()));
      SortedSet<int> orAdd2 = this._pseudoFiles.GetOrAdd(path, (Func<string, SortedSet<int>>) (p => new SortedSet<int>()));
      lock (orAdd1)
      {
        orAdd1.Add(result);
        orAdd2.Remove(result);
      }
    }
    catch (Exception ex)
    {
      FileWatcher._log.Debug(ex, "Error in FileWatcher.ProcessFile " + path);
    }
  }

  private void RemoveFile(string path)
  {
    try
    {
      string withoutExtension = Path.GetFileNameWithoutExtension(path);
      string extension = Path.GetExtension(path);
      Match match = FileWatcher._regex.Match(withoutExtension);
      int result = 0;
      if (match.Success)
      {
        path = withoutExtension.Substring(0, match.Index) + extension;
        int.TryParse(match.Value.Substring(1, match.Value.Length - 2), out result);
      }
      path = Path.GetFileName(path).ToLowerInvariant();
      SortedSet<int> orAdd1 = this._files.GetOrAdd(path, (Func<string, SortedSet<int>>) (p => new SortedSet<int>()));
      SortedSet<int> orAdd2 = this._pseudoFiles.GetOrAdd(path, (Func<string, SortedSet<int>>) (p => new SortedSet<int>()));
      lock (orAdd1)
      {
        orAdd1.Remove(result);
        orAdd2.Remove(result);
      }
    }
    catch (Exception ex)
    {
      FileWatcher._log.Debug(ex, "Error in FileWatcher.RemoveFile " + path);
    }
  }

  public void Dispose()
  {
    try
    {
      try
      {
        this._fsDirWatcher?.Dispose();
      }
      catch
      {
      }
      this._fsDirWatcher = (FileSystemWatcher) null;
      try
      {
        this._fsWatcher?.Dispose();
      }
      catch
      {
      }
      this._fsWatcher = (FileSystemWatcher) null;
      this._files?.Clear();
      this._pseudoFiles?.Clear();
    }
    catch (Exception ex)
    {
      FileWatcher._log.Debug(ex, "Error in FileWatcher.Dispose");
    }
  }
}
