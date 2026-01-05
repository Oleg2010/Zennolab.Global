// Decompiled with JetBrains decompiler
// Type: Global.SettingsManager.BaseSettings
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.Properties;
using NLog;
using System;
using System.Collections.Generic;
using System.IO;
using ZennoLab.LogLibrary;

#nullable disable
namespace Global.SettingsManager;

public class BaseSettings
{
  private static Logger Log = LogManager.GetCurrentClassLogger();
  private readonly Dictionary<string, SettingsDataStructure> _settingsStructures;

  public BaseSettings()
  {
    this._settingsStructures = new Dictionary<string, SettingsDataStructure>();
  }

  public BaseSetingsFileManagerAnswer AddSettingsDirectory(string directoryName)
  {
    try
    {
      foreach (FileSystemInfo file in new DirectoryInfo(directoryName).GetFiles("*.settings"))
      {
        int num = (int) this.AddSettingsFile(file.FullName);
      }
    }
    catch (Exception ex)
    {
      InternalError.PutError(InternalErrorStruct.ErrorType.Error, ZennoLab_GlobalStringResources.добавление_директории_с_настройка, ex.Message, "SettingsManager");
    }
    return BaseSetingsFileManagerAnswer.GeneralError;
  }

  public BaseSetingsFileManagerAnswer AddSettingsFile(string fileName)
  {
    if (this._settingsStructures.ContainsKey(fileName))
      return BaseSetingsFileManagerAnswer.FileAlreadyExistsInTheList;
    if (!File.Exists(fileName))
      return BaseSetingsFileManagerAnswer.FileDoesNotExists;
    SettingsDataStructure settingsDataStructure;
    try
    {
      settingsDataStructure = new SettingsDataStructure(fileName);
    }
    catch (Exception ex)
    {
      BaseSettings.Log.Debug(ex, "failed to load SettingsDataStructure");
      return BaseSetingsFileManagerAnswer.FileDoesNotContainSettings;
    }
    this._settingsStructures.Add(fileName, settingsDataStructure);
    return BaseSetingsFileManagerAnswer.Success;
  }

  public BaseSetingsFileManagerAnswer RemoveSettingsFile(string fileName)
  {
    if (!this._settingsStructures.ContainsKey(fileName))
      return BaseSetingsFileManagerAnswer.FileDoesNotExists;
    this._settingsStructures.Remove(fileName);
    return BaseSetingsFileManagerAnswer.Success;
  }

  public SettingsDataStructure GetSettingsStructure(string fileName)
  {
    return !this._settingsStructures.ContainsKey(fileName) ? (SettingsDataStructure) null : this._settingsStructures[fileName];
  }
}
