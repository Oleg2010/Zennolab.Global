// Decompiled with JetBrains decompiler
// Type: Global.FileSystem.FileHelper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using NLog;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Text.RegularExpressions;
using System.Threading;

#nullable disable
namespace Global.FileSystem;

public class FileHelper
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  private static bool _safeWriting = GlobalSettings.Settings.ReadSetting<bool>("ZennoPoster", "FileManager", "SafeWriteFiles", (object) false);

  public static void CopyDirectory(string sourceDir, string destDir)
  {
    if (!Directory.Exists(destDir))
      Directory.CreateDirectory(destDir);
    DirectoryInfo directoryInfo1 = new DirectoryInfo(sourceDir);
    DirectoryInfo directoryInfo2 = new DirectoryInfo(destDir);
    foreach (FileInfo file in directoryInfo1.GetFiles())
      file.CopyTo(Path.Combine(directoryInfo2.FullName, file.Name), true);
    foreach (DirectoryInfo directory in directoryInfo1.GetDirectories())
      FileHelper.CopyDirectory(directory.FullName, directoryInfo2.CreateSubdirectory(directory.Name).FullName);
  }

  public string CreatePath(string tempPath, string dirPath, string syncDirName, int maxLen = 255 /*0xFF*/)
  {
    FileWatcher fileWatcher = FileWatcherFactory.Get(dirPath);
    tempPath = Path.Combine(dirPath, fileWatcher.GetFileName(tempPath));
    return tempPath;
  }

  public static string ConvertToWinFormat(string text)
  {
    return text.Replace("\\", "").Replace("/", "").Replace(":", "").Replace("*", "").Replace("?", "").Replace("<", "").Replace(">", "").Replace("\"", "").Replace("|", "").Replace("\r", "").Replace("\r\n", "").Replace("\n", "");
  }

  public static string GenerateScope(string filePath)
  {
    string[] source = filePath.Split(new string[1]{ "\\" }, StringSplitOptions.RemoveEmptyEntries);
    if (source.Length <= 1)
      return "commonSync";
    string text = string.Join("_", ((IEnumerable<string>) source).Select<string, string>((Func<string, string>) (t => t.Length <= 3 ? t : t.Substring(0, 3))));
    if (text.Length > 70)
      text = text.Substring(0, 70);
    return FileHelper.ConvertToWinFormat(text);
  }

  public static void WriteAllText(string path, string data, bool force = false)
  {
    string directoryName = Path.GetDirectoryName(path);
    if (!Directory.Exists(directoryName))
      Directory.CreateDirectory(directoryName);
    if (FileHelper._safeWriting | force)
    {
      FileHelper.SafeWriteAllText(path, data);
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path))
        streamWriter.Write(data);
    }
  }

  public static void WriteAllBytes(string path, byte[] data, bool force = false)
  {
    string directoryName = Path.GetDirectoryName(path);
    if (!Directory.Exists(directoryName))
      Directory.CreateDirectory(directoryName);
    if (FileHelper._safeWriting | force)
      FileHelper.SafeWriteAllBytes(path, data);
    else
      File.WriteAllBytes(path, data);
  }

  public static void WriteAllStream(string path, Stream data, byte[] prefix = null, bool force = false)
  {
    string directoryName = Path.GetDirectoryName(path);
    if (!Directory.Exists(directoryName))
      Directory.CreateDirectory(directoryName);
    if (FileHelper._safeWriting | force)
    {
      FileHelper.SafeWriteAllStream(path, data, prefix);
    }
    else
    {
      using (StreamWriter streamWriter = new StreamWriter(path))
      {
        if (prefix != null)
          streamWriter.BaseStream.Write(prefix, 0, prefix.Length);
        data.Position = 0L;
        data.CopyTo(streamWriter.BaseStream);
      }
    }
  }

  public static void RotateFiles(string path, int maxCount = 5)
  {
    if (!File.Exists(path))
      return;
    DirectoryInfo parent = Directory.GetParent(path);
    FileInfo fileInfo1 = new FileInfo(path);
    string str = fileInfo1.Name.Replace(fileInfo1.Extension, "");
    string extension = fileInfo1.Extension;
    if (maxCount != -1)
    {
      string path1 = $"{parent}\\{str}.{maxCount}{extension}";
      if (File.Exists(path1))
        File.Delete(path1);
    }
    List<FileInfo> list = ((IEnumerable<FileInfo>) parent.GetFiles($"{str}.*{extension}")).ToList<FileInfo>();
    Regex regex = new Regex($"(?<={str}.)\\d+(?={extension})");
    List<int> source = new List<int>();
    for (int index = list.Count - 1; index >= 0; --index)
    {
      FileInfo fileInfo2 = list[index];
      int result;
      if (int.TryParse(regex.Match(fileInfo2.Name).Value, out result) && result >= 1 && (maxCount == -1 || result <= maxCount - 1))
        source.Add(result);
    }
    foreach (int num in source.OrderByDescending<int, int>((Func<int, int>) (o => o)).ToList<int>())
      File.Move($"{parent}\\{str}.{num}{extension}", $"{parent}\\{str}.{num + 1}{extension}");
    File.Move(path, $"{parent}\\{str}.1{extension}");
  }

  public static void SmartCleanAndRotateFiles(
    string path,
    Func<TimeSpan, int> getCategoryForTimespan,
    Func<int, TimeSpan> getMinTimeDiffForCategory)
  {
    if (!File.Exists(path))
      return;
    DirectoryInfo parent = Directory.GetParent(path);
    FileInfo fileInfo1 = new FileInfo(path);
    string str = fileInfo1.Name.Replace(fileInfo1.Extension, "");
    string extension = fileInfo1.Extension;
    string searchPattern = $"{str}.*{extension}";
    List<FileInfo> list1 = ((IEnumerable<FileInfo>) parent.GetFiles(searchPattern)).ToList<FileInfo>();
    Regex regex = new Regex($"(?<={str}.)\\d+(?={extension})");
    int result;
    Func<FileInfo, bool> predicate = (Func<FileInfo, bool>) (f => int.TryParse(regex.Match(f.Name).Value, out result) && result >= 1);
    List<FileInfo> list2 = list1.Where<FileInfo>(predicate).ToList<FileInfo>();
    DateTime now = DateTime.Now;
    Dictionary<int, (TimeSpan, List<(FileInfo, TimeSpan)>)> dictionary = new Dictionary<int, (TimeSpan, List<(FileInfo, TimeSpan)>)>();
    foreach (FileInfo fileInfo2 in list2)
    {
      TimeSpan timeSpan = now - fileInfo2.LastWriteTime;
      int key = getCategoryForTimespan(timeSpan);
      if (!dictionary.ContainsKey(key))
        dictionary.Add(key, (getMinTimeDiffForCategory(key), new List<(FileInfo, TimeSpan)>()));
      dictionary[key].Item2.Add((fileInfo2, timeSpan));
    }
    foreach (KeyValuePair<int, (TimeSpan, List<(FileInfo, TimeSpan)>)> keyValuePair in dictionary)
    {
      (TimeSpan, List<(FileInfo, TimeSpan)>) valueTuple1 = keyValuePair.Value;
      TimeSpan timeSpan = valueTuple1.Item1;
      if (!(timeSpan == TimeSpan.MinValue))
      {
        if (timeSpan == TimeSpan.MaxValue)
        {
          valueTuple1.Item2.ForEach((Action<(FileInfo, TimeSpan)>) (f => f.File.Delete()));
        }
        else
        {
          List<(FileInfo, TimeSpan)> list3 = valueTuple1.Item2.OrderByDescending<(FileInfo, TimeSpan), TimeSpan>((Func<(FileInfo, TimeSpan), TimeSpan>) (f => f.Lifetime)).ToList<(FileInfo, TimeSpan)>();
          if (list3.Count != 0)
          {
            (FileInfo, TimeSpan) valueTuple2 = list3[0];
            for (int index = 1; index < list3.Count; ++index)
            {
              (FileInfo, TimeSpan) tuple = list3[index];
              if (valueTuple2.Item2 - tuple.Item2 < timeSpan)
                tuple.Item1.Delete();
              else
                valueTuple2 = tuple;
            }
          }
        }
      }
    }
    FileHelper.RotateFiles(path, -1);
  }

  private static void SafeWriteAllText(string path, string data)
  {
    string str = path + ".tmp";
    if (File.Exists(str))
      File.Delete(str);
    FileOptions options = true ? FileOptions.WriteThrough : FileOptions.None;
    int bufferSize = 4096 /*0x1000*/;
    using (FileStream fileStream = new FileStream(str, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None, bufferSize, options))
    {
      using (StreamWriter streamWriter = new StreamWriter((Stream) fileStream))
      {
        streamWriter.Write(data);
        streamWriter.Flush();
        if (!FileHelper.FlushFileBuffers(fileStream.Handle))
          throw new Win32Exception(Marshal.GetLastWin32Error(), "Win32 FlushFileBuffers returned error for " + fileStream.Name);
      }
    }
    if (File.Exists(path))
      File.Delete(path);
    File.Move(str, path);
  }

  private static void SafeWriteAllBytes(string path, byte[] data)
  {
    string str = path + ".tmp";
    if (File.Exists(str))
      File.Delete(str);
    FileOptions options = true ? FileOptions.WriteThrough : FileOptions.None;
    int bufferSize = 4096 /*0x1000*/;
    using (FileStream fileStream = new FileStream(str, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None, bufferSize, options))
    {
      fileStream.Write(data, 0, data.Length);
      fileStream.Flush();
      if (!FileHelper.FlushFileBuffers(fileStream.Handle))
        throw new Win32Exception(Marshal.GetLastWin32Error(), "Win32 FlushFileBuffers returned error for " + fileStream.Name);
    }
    if (File.Exists(path))
      File.Delete(path);
    File.Move(str, path);
  }

  private static void SafeWriteAllStream(string path, Stream data, byte[] prefix = null)
  {
    string str = path + ".tmp";
    if (File.Exists(str))
      File.Delete(str);
    FileOptions options = true ? FileOptions.WriteThrough : FileOptions.None;
    int bufferSize = 4096 /*0x1000*/;
    using (FileStream destination = new FileStream(str, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None, bufferSize, options))
    {
      if (prefix != null)
        destination.Write(prefix, 0, prefix.Length);
      data.Position = 0L;
      data.CopyTo((Stream) destination);
      if (!FileHelper.FlushFileBuffers(destination.Handle))
        throw new Win32Exception(Marshal.GetLastWin32Error(), "Win32 FlushFileBuffers returned error for " + destination.Name);
    }
    if (File.Exists(path))
      File.Delete(path);
    File.Move(str, path);
  }

  [DllImport("kernel32", SetLastError = true)]
  private static extern bool FlushFileBuffers(IntPtr handle);

  public class MutexLocker : IDisposable
  {
    private readonly Mutex _mutex;
    private readonly bool _hasHandle;
    private readonly string _scope;

    public MutexLocker(string path)
    {
      try
      {
        this._scope = FileHelper.ConvertToWinFormat(path.Replace('\\', '_').Replace('.', '_'));
        MutexAccessRule rule = new MutexAccessRule((IdentityReference) new SecurityIdentifier(WellKnownSidType.WorldSid, (SecurityIdentifier) null), MutexRights.FullControl, AccessControlType.Allow);
        MutexSecurity mutexSecurity = new MutexSecurity();
        mutexSecurity.AddAccessRule(rule);
        bool createdNew;
        this._mutex = new Mutex(false, this._scope, out createdNew, mutexSecurity);
        this._hasHandle = this._mutex.WaitOne(15000, false);
      }
      catch (AbandonedMutexException ex)
      {
        this._hasHandle = true;
      }
      catch (Exception ex)
      {
        FileHelper._log.Debug(ex, "Error in MutexLocker. Couldn't get mutex.");
      }
    }

    public void Dispose()
    {
      if (this._mutex == null || !this._hasHandle)
        return;
      this._mutex.ReleaseMutex();
    }
  }

  public class FileLocker : IDisposable
  {
    private readonly string _scope;
    private readonly FileStream _fileSync;

    public FileLocker(string path, string dirSync = null, bool isPathSync = false)
    {
      try
      {
        if (isPathSync)
        {
          this._scope = path;
        }
        else
        {
          if (string.IsNullOrWhiteSpace(dirSync))
            dirSync = new FileInfo(path).DirectoryName;
          if (!Directory.Exists(dirSync))
            Directory.CreateDirectory(dirSync);
          this._scope = Path.Combine(dirSync, FileHelper.GenerateScope(path));
        }
      }
      catch (Exception ex)
      {
        FileHelper._log.Debug(ex, "Error in FileLocker.LockScope. Couldn't get sync file name.");
      }
      try
      {
        bool flag = false;
        DateTime now = DateTime.Now;
        TimeSpan timeSpan = new TimeSpan(0, 0, 15);
        while (!flag)
        {
          if (!(DateTime.Now - now < timeSpan))
            break;
          try
          {
            this._fileSync = File.Open(this._scope, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
            File.SetAttributes(this._scope, File.GetAttributes(this._scope) | FileAttributes.Hidden);
            flag = true;
          }
          catch
          {
            Thread.Sleep(50);
          }
        }
      }
      catch (Exception ex)
      {
        FileHelper._log.Debug(ex, "Error in FileLocker.LockScope. Couldn't get sync file.");
      }
    }

    public void Dispose()
    {
      try
      {
        this._fileSync?.Close();
        try
        {
          File.Delete(this._scope);
        }
        catch
        {
        }
      }
      catch (Exception ex)
      {
        FileHelper._log.Debug(ex, "Error in FileLocker.LockScope. Couldn't release sync file.");
      }
    }
  }
}
