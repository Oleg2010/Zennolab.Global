// Decompiled with JetBrains decompiler
// Type: Global.NtfsHelpers.IO.FileSystem
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Permissions;

#nullable disable
namespace Global.NtfsHelpers.IO;

public static class FileSystem
{
  private static FileSystemInfo CreateInfo(string path)
  {
    path = !string.IsNullOrEmpty(path) ? Path.GetFullPath(path) : throw new ArgumentNullException(nameof (path));
    return !File.Exists(path) && Directory.Exists(path) ? (FileSystemInfo) new DirectoryInfo(path) : (FileSystemInfo) new FileInfo(path);
  }

  public static IList<AlternateDataStreamInfo> ListAlternateDataStreams(this FileSystemInfo file)
  {
    if (file == null)
      throw new ArgumentNullException(nameof (file));
    string path = file.Exists ? file.FullName : throw new FileNotFoundException((string) null, file.FullName);
    new FileIOPermission(FileIOPermissionAccess.Read, path).Demand();
    return (IList<AlternateDataStreamInfo>) SafeNativeMethods.ListStreams(path).Select<SafeNativeMethods.Win32StreamInfo, AlternateDataStreamInfo>((Func<SafeNativeMethods.Win32StreamInfo, AlternateDataStreamInfo>) (s => new AlternateDataStreamInfo(path, s))).ToList<AlternateDataStreamInfo>().AsReadOnly();
  }

  public static IList<AlternateDataStreamInfo> ListAlternateDataStreams(string filePath)
  {
    return !string.IsNullOrEmpty(filePath) ? FileSystem.CreateInfo(filePath).ListAlternateDataStreams() : throw new ArgumentNullException(nameof (filePath));
  }

  public static bool AlternateDataStreamExists(this FileSystemInfo file, string streamName)
  {
    if (file == null)
      throw new ArgumentNullException(nameof (file));
    SafeNativeMethods.ValidateStreamName(streamName);
    return -1 != SafeNativeMethods.SafeGetFileAttributes(SafeNativeMethods.BuildStreamPath(file.FullName, streamName));
  }

  public static bool AlternateDataStreamExists(string filePath, string streamName)
  {
    return !string.IsNullOrEmpty(filePath) ? FileSystem.CreateInfo(filePath).AlternateDataStreamExists(streamName) : throw new ArgumentNullException(nameof (filePath));
  }

  public static AlternateDataStreamInfo GetAlternateDataStream(
    this FileSystemInfo file,
    string streamName,
    FileMode mode)
  {
    if (file == null)
      throw new ArgumentNullException(nameof (file));
    if (!file.Exists)
      throw new FileNotFoundException((string) null, file.FullName);
    SafeNativeMethods.ValidateStreamName(streamName);
    if (FileMode.Truncate == mode || FileMode.Append == mode)
      throw new NotSupportedException($"The specified mode '{mode}' is not supported.");
    new FileIOPermission(FileMode.Open == mode ? FileIOPermissionAccess.Read : FileIOPermissionAccess.Read | FileIOPermissionAccess.Write, file.FullName).Demand();
    string str = SafeNativeMethods.BuildStreamPath(file.FullName, streamName);
    bool exists = -1 != SafeNativeMethods.SafeGetFileAttributes(str);
    if (!exists && FileMode.Open == mode)
      throw new IOException($"The specified alternate data stream '{streamName}' does not exist on file '{file.Name}'.");
    if (exists && FileMode.CreateNew == mode)
      throw new IOException($"The specified alternate data stream '{streamName}' already exists on file '{file.Name}'.");
    return new AlternateDataStreamInfo(file.FullName, streamName, str, exists);
  }

  public static AlternateDataStreamInfo GetAlternateDataStream(
    this FileSystemInfo file,
    string streamName)
  {
    return file.GetAlternateDataStream(streamName, FileMode.OpenOrCreate);
  }

  public static AlternateDataStreamInfo GetAlternateDataStream(
    string filePath,
    string streamName,
    FileMode mode)
  {
    if (string.IsNullOrEmpty(filePath))
      throw new ArgumentNullException(nameof (filePath));
    return FileSystem.CreateInfo(filePath).GetAlternateDataStream(streamName, mode);
  }

  public static AlternateDataStreamInfo GetAlternateDataStream(string filePath, string streamName)
  {
    return FileSystem.GetAlternateDataStream(filePath, streamName, FileMode.OpenOrCreate);
  }

  public static bool DeleteAlternateDataStream(this FileSystemInfo file, string streamName)
  {
    if (file == null)
      throw new ArgumentNullException(nameof (file));
    SafeNativeMethods.ValidateStreamName(streamName);
    new FileIOPermission(FileIOPermissionAccess.Write, file.FullName).Demand();
    bool flag = false;
    if (file.Exists)
    {
      string name = SafeNativeMethods.BuildStreamPath(file.FullName, streamName);
      if (-1 != SafeNativeMethods.SafeGetFileAttributes(name))
        flag = SafeNativeMethods.SafeDeleteFile(name);
    }
    return flag;
  }

  public static bool DeleteAlternateDataStream(string filePath, string streamName)
  {
    return !string.IsNullOrEmpty(filePath) ? FileSystem.CreateInfo(filePath).DeleteAlternateDataStream(streamName) : throw new ArgumentNullException(nameof (filePath));
  }
}
