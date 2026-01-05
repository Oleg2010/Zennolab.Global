// Decompiled with JetBrains decompiler
// Type: Global.SettingsManager.SettingsDataStructure
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.XtraEditors;
using Global.Properties;
using Global.Utilities;
using Global.ZennoExtensions;
using Global.ZennoLab.Json;
using NLog;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Serialization;
using ZennoLab.LogLibrary;

#nullable disable
namespace Global.SettingsManager;

public class SettingsDataStructure
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  private DataColumn _dataColumnMainGroup;
  private DataColumn _dataColumnSubGroup;
  private DataColumn _dataColumnName;
  private DataColumn _dataColumnType;
  private DataColumn _dataColumnValue;
  private string _currentFileName;
  private readonly ConcurrentDictionary<(string MainGroup, string SubGroup, string Name, bool NeedXmlDeserialization), object> _cache;
  private readonly ConcurrentDictionary<(string MainGroup, string SubGroup, string Name), List<EventHandler<SettingsDataEventArgs>>> _subscribes;
  private readonly object _readerWriterLock = new object();
  private readonly string _currentFileNameMutex;
  private readonly bool _readonly;
  public const string ClnMainGroup = "clnMainGroup";
  public const string ClnSubGroup = "clnSubGroup";
  public const string ClnName = "clnName";
  public const string ClnType = "clnType";
  public const string ClnValue = "clnValue";
  private bool _cumulativeChange;
  private FileSystemWatcher _fileSystemWatcher;

  public SettingsDataStructure(
    string filename,
    bool ignoreLoadingFail = false,
    bool trackFile = false,
    bool @readonly = true)
  {
    this._readonly = @readonly;
    this._currentFileName = filename;
    this._currentFileNameMutex = "Global\\Zenno_" + Path.GetFileName(filename);
    this._cache = new ConcurrentDictionary<(string, string, string, bool), object>();
    this._dataColumnMainGroup = new DataColumn()
    {
      ColumnName = "clnMainGroup"
    };
    this._dataColumnSubGroup = new DataColumn()
    {
      ColumnName = "clnSubGroup"
    };
    this._dataColumnName = new DataColumn()
    {
      ColumnName = "clnName"
    };
    this._dataColumnType = new DataColumn()
    {
      ColumnName = "clnType"
    };
    this._dataColumnValue = new DataColumn()
    {
      ColumnName = "clnValue"
    };
    this.DataSource = new DataTable();
    this.DataSource.Columns.AddRange(new DataColumn[5]
    {
      this._dataColumnMainGroup,
      this._dataColumnSubGroup,
      this._dataColumnName,
      this._dataColumnType,
      this._dataColumnValue
    });
    this._subscribes = new ConcurrentDictionary<(string, string, string), List<EventHandler<SettingsDataEventArgs>>>();
    int num = this.LoadFromFile() ? 1 : 0;
    if (num == 0 && !ignoreLoadingFail)
      throw new Exception("failed to load SettingsDataStructure from file");
    if ((num & (trackFile ? 1 : 0)) == 0)
      return;
    this.TrackCurrentFile();
  }

  public event EventHandler<SettingsDataEventArgs> SettingsChanged;

  public DataTable DataSource { get; private set; }

  public string FileName { get; private set; }

  private bool LoadFromFile(bool isRefresh = false)
  {
    int attempts = isRefresh ? 7 : 3;
    string str1 = $"\tisRefresh = {isRefresh}";
    lock (this)
    {
      try
      {
        DataTable dataTable = (DataTable) null;
        try
        {
          string jsFileName = this._currentFileName + ".json";
          if (File.Exists(jsFileName))
          {
            this.FileName = jsFileName;
            string str2;
            using (Mutex mutex = new Mutex(false, this._currentFileNameMutex))
            {
              mutex.WaitOne(1000);
              str2 = AttemptMakerHelper.AttemptAction<string>((Func<string>) (() => File.ReadAllText(jsFileName)), (Action) (() => Thread.Sleep(30)), attempts);
              mutex.ReleaseMutex();
            }
            dataTable = JsonConvert.DeserializeObject<DataTable>(str2);
          }
          else if (File.Exists(this._currentFileName))
          {
            this.FileName = this._currentFileName;
            byte[] buffer;
            using (Mutex mutex = new Mutex(false, this._currentFileNameMutex))
            {
              mutex.WaitOne(1000);
              buffer = AttemptMakerHelper.AttemptAction<byte[]>((Func<byte[]>) (() => File.ReadAllBytes(this._currentFileName)), (Action) (() => Thread.Sleep(30)), attempts);
              mutex.ReleaseMutex();
            }
            MemoryStream memoryStream = new MemoryStream(buffer);
            memoryStream.Position = 0L;
            using (MemoryStream serializationStream = memoryStream)
              dataTable = (DataTable) new BinaryFormatter().Deserialize((Stream) serializationStream);
          }
        }
        catch (Exception ex)
        {
          SettingsDataStructure._log.Error(ex, ZennoLab_GlobalStringResources.загрузка_файла_настроек + str1);
          SettingsDataStructure._log.Error("File name: " + this._currentFileName);
        }
        if (dataTable == null || dataTable.Columns.Count < 5)
        {
          SettingsDataStructure._log.Error($"Settings File load error. File name: {this._currentFileName}{str1}");
          return false;
        }
        this.DataSource = dataTable;
        this._dataColumnMainGroup = this.DataSource.Columns[0];
        this._dataColumnSubGroup = this.DataSource.Columns[1];
        this._dataColumnName = this.DataSource.Columns[2];
        this._dataColumnType = this.DataSource.Columns[3];
        this._dataColumnValue = this.DataSource.Columns[4];
        if (isRefresh)
        {
          foreach ((string MainGroup, string SubGroup, string Name, bool NeedXmlDeserialization) key in (IEnumerable<(string MainGroup, string SubGroup, string Name, bool NeedXmlDeserialization)>) this._cache.Keys)
          {
            object obj1;
            this._cache.TryGetValue(key, out obj1);
            object obj2 = this.ReadSetting(key.MainGroup, key.SubGroup, key.Name, key.NeedXmlDeserialization, (object) null, false);
            if (((this.SettingsChanged != null ? 1 : (this._subscribes.TryGetValue((key.MainGroup, key.SubGroup, key.Name), out List<EventHandler<SettingsDataEventArgs>> _) ? 1 : 0)) & (key.NeedXmlDeserialization ? (this.SerializeXML(obj1) != this.SerializeXML(obj2) ? 1 : 0) : (obj1.ToString() != obj2.ToString() ? 1 : 0))) != 0)
              this.InvokeSettingsChanged(key.MainGroup, key.SubGroup, key.Name, obj2);
          }
        }
        return true;
      }
      catch (Exception ex)
      {
        SettingsDataStructure._log.Error(ex, ZennoLab_GlobalStringResources.загрузка_файла_настроек + str1);
        SettingsDataStructure._log.Error("File name: " + this._currentFileName);
        return false;
      }
    }
  }

  private bool SaveToFile()
  {
    this._cumulativeChange = false;
    if (this._readonly)
      return true;
    lock (this)
    {
      try
      {
        if (this._fileSystemWatcher != null)
          this._fileSystemWatcher.EnableRaisingEvents = false;
        string contents = JsonConvert.SerializeObject((object) this.DataSource, Formatting.Indented);
        using (Mutex mutex = new Mutex(false, this._currentFileNameMutex))
        {
          mutex.WaitOne(1000);
          File.WriteAllText(this._currentFileName + ".json", contents);
          mutex.ReleaseMutex();
        }
        return true;
      }
      catch (Exception ex)
      {
        SettingsDataStructure._log.Error(ex, ZennoLab_GlobalStringResources.сохранение_файла_настроек);
        SettingsDataStructure._log.Error("File name: " + this._currentFileName);
        this._cumulativeChange = true;
        return false;
      }
      finally
      {
        if (this._fileSystemWatcher != null)
          this._fileSystemWatcher.EnableRaisingEvents = true;
      }
    }
  }

  public object ReadSetting(string mainGroup, string subGroup, string name, object defaultValue = null)
  {
    return this.ReadSetting(mainGroup, subGroup, name, false, defaultValue);
  }

  public T ReadSetting<T>(
    string mainGroup,
    string subGroup,
    string name,
    object defaultValue = null,
    bool needXmlDeserialization = false)
  {
    object obj1 = this.ReadSetting(mainGroup, subGroup, name, needXmlDeserialization, defaultValue);
    if (obj1 == null)
      return default (T);
    try
    {
      return (T) obj1;
    }
    catch (Exception ex1)
    {
      SettingsDataStructure._log.Trace(ex1, $"ReadSetting {name}. Error convert to {typeof (T)}");
      string str = obj1.ToString();
      try
      {
        T obj2 = (T) Convert.ChangeType((object) str, typeof (T));
        this.WriteSetting(mainGroup, subGroup, name, (object) obj2);
        return obj2;
      }
      catch (Exception ex2)
      {
        SettingsDataStructure._log.Debug(ex2, $"ReadSetting {name}. Error try change type to {typeof (T)}");
      }
      if (defaultValue != null)
        return (T) defaultValue;
    }
    return default (T);
  }

  public object ReadSetting(
    string mainGroup,
    string subGroup,
    string name,
    bool needDeserialization,
    object defaultValue,
    bool canReadFromCache = true)
  {
    (string, string, string, bool) key = (mainGroup, subGroup, name, needDeserialization);
    object retObject = (object) null;
    try
    {
      if (canReadFromCache)
      {
        if (this._cache.TryGetValue(key, out retObject))
          return retObject;
      }
    }
    catch (Exception ex)
    {
      SettingsDataStructure._log.Trace(ex, "Search parameter in cache: " + name);
    }
    lock (this._readerWriterLock)
    {
      if (canReadFromCache && this._cache.TryGetValue(key, out retObject))
        return retObject;
      try
      {
        IEnumerable<DataRow> source1 = new LinqList<DataRow>((IEnumerable) this.DataSource.Rows).Where<DataRow>((System.Func<DataRow, bool>) (r => object.Equals(r["clnMainGroup"], (object) mainGroup) && object.Equals(r["clnSubGroup"], (object) subGroup) && object.Equals(r["clnName"], (object) name)));
        if (!(source1 is DataRow[] source2))
          source2 = source1.ToArray<DataRow>();
        if (source2.Length > 1)
          throw new Exception("More than one parameters was found");
        DataRow dataRow = source2.Length == 1 ? ((IEnumerable<DataRow>) source2).First<DataRow>() : throw new Exception("Parameter not found");
        if (needDeserialization)
        {
          XmlSerializer xmlSerializer = new XmlSerializer(Type.GetType(dataRow["clnType"].ToString()));
          MemoryStream memoryStream1 = new MemoryStream(Encoding.Default.GetBytes(dataRow["clnValue"].ToString()));
          memoryStream1.Position = 0L;
          MemoryStream memoryStream2 = memoryStream1;
          retObject = xmlSerializer.Deserialize((Stream) memoryStream2);
          return retObject;
        }
        switch (dataRow["clnType"].ToString())
        {
          case "System.Boolean":
            retObject = (object) Convert.ToBoolean(dataRow["clnValue"].ToString());
            return retObject;
          case "System.Int32":
            retObject = (object) Convert.ToInt32(dataRow["clnValue"].ToString());
            return retObject;
          default:
            retObject = dataRow["clnValue"];
            return retObject;
        }
      }
      catch (Exception ex)
      {
        SettingsDataStructure._log.Trace($"Search parameter: {name}|{ex.Message}");
      }
      finally
      {
        if (retObject != null)
          this._cache.AddOrUpdate(key, retObject, (Func<(string, string, string, bool), object, object>) ((s, o) => retObject));
      }
      if (defaultValue != null)
        this.WriteSettingInternal(mainGroup, subGroup, name, defaultValue);
    }
    return defaultValue;
  }

  public bool WriteSetting(
    string mainGroup,
    string subGroup,
    string name,
    object value,
    bool riseEvent = true)
  {
    lock (this._readerWriterLock)
      return this.WriteSettingInternal(mainGroup, subGroup, name, value, riseEvent);
  }

  public bool WriteSetting(
    params (string mainGroup, string subGroup, string name, object value)[] settings)
  {
    bool flag = true;
    lock (this._readerWriterLock)
    {
      foreach ((string mainGroup, string subGroup, string name, object value) setting in settings)
      {
        (string mainGroup, string subGroup, string name, object value) tuple = setting;
        if (!(tuple.mainGroup == (string) null) || !(tuple.subGroup == (string) null) || !(tuple.name == (string) null) || tuple.value != null)
          flag &= this.WriteSettingInternal(setting.mainGroup, setting.subGroup, setting.name, setting.value, save: false);
      }
    }
    return this.SaveToFile() & flag;
  }

  public bool WriteSetting(
    params (string mainGroup, string subGroup, string name, object value, bool riseEvent)[] settings)
  {
    bool flag = true;
    lock (this._readerWriterLock)
    {
      foreach ((string mainGroup, string subGroup, string name, object value, bool riseEvent) setting in settings)
      {
        (string mainGroup, string subGroup, string name, object value, bool riseEvent) tuple = setting;
        if (!(tuple.mainGroup == (string) null) || !(tuple.subGroup == (string) null) || !(tuple.name == (string) null) || tuple.value != null || tuple.riseEvent)
          flag &= this.WriteSettingInternal(setting.mainGroup, setting.subGroup, setting.name, setting.value, setting.riseEvent, false);
      }
    }
    return this.SaveToFile() & flag;
  }

  private bool WriteSettingInternal(
    string mainGroup,
    string subGroup,
    string name,
    object value,
    bool riseEvent = true,
    bool save = true)
  {
    try
    {
      string str1 = value.GetType().ToString();
      bool flag1 = str1 == "System.Int32" || str1 == "System.Boolean" || str1 == "System.String";
      this._cache.AddOrUpdate((mainGroup, subGroup, name, !flag1), value, (Func<(string, string, string, bool), object, object>) ((s, o) => value));
      IEnumerable<DataRow> source1 = new LinqList<DataRow>((IEnumerable) this.DataSource.Rows).Where<DataRow>((System.Func<DataRow, bool>) (r => object.Equals(r["clnMainGroup"], (object) mainGroup) && object.Equals(r["clnSubGroup"], (object) subGroup) && object.Equals(r["clnName"], (object) name)));
      if (!(source1 is DataRow[] dataRowArray))
        dataRowArray = source1.ToArray<DataRow>();
      DataRow[] source2 = dataRowArray;
      if (!((IEnumerable<DataRow>) source2).Any<DataRow>())
      {
        this._cumulativeChange = true;
        return this.AddSettings(mainGroup, subGroup, name, value, save);
      }
      DataRow dataRow = source2.Length == 1 ? ((IEnumerable<DataRow>) source2).First<DataRow>() : throw new Exception(ZennoLab_GlobalStringResources.найдено_более_одной_настройки);
      int num1 = this.SettingsChanged != null ? 1 : (this._subscribes.TryGetValue((mainGroup, subGroup, name), out List<EventHandler<SettingsDataEventArgs>> _) ? 1 : 0);
      bool flag2;
      if (flag1)
      {
        string str2 = value.ToString();
        flag2 = dataRow["clnValue"].ToString() != str2;
        dataRow["clnValue"] = (object) str2;
        dataRow["clnType"] = (object) str1;
      }
      else
      {
        string str3 = this.SerializeXML(value);
        flag2 = dataRow["clnValue"].ToString() != str3;
        dataRow["clnValue"] = (object) str3;
      }
      int num2 = flag2 ? 1 : 0;
      if ((num1 & num2 & (riseEvent ? 1 : 0)) != 0)
        this.InvokeSettingsChanged(mainGroup, subGroup, name, value);
      if (save)
      {
        if (flag2 || this._cumulativeChange)
          return this.SaveToFile();
      }
      else if (flag2)
        this._cumulativeChange = true;
      return true;
    }
    catch (Exception ex)
    {
      InternalError.PutError(InternalErrorStruct.ErrorType.Error, ZennoLab_GlobalStringResources.поиск_настройки_ + name, ex.Message, ZennoLab_GlobalStringResources.менеджер_настроек);
      return false;
    }
  }

  private string SerializeXML(object obj)
  {
    XmlSerializer xmlSerializer = new XmlSerializer(obj.GetType());
    MemoryStream memoryStream1 = new MemoryStream();
    MemoryStream memoryStream2 = memoryStream1;
    object o = obj;
    xmlSerializer.Serialize((Stream) memoryStream2, o);
    memoryStream1.Position = 0L;
    return Encoding.Default.GetString(memoryStream1.ToArray()).Replace("\r\n", " ");
  }

  private bool AddSettings(
    string mainGroup,
    string subGroup,
    string name,
    object parameter,
    bool save)
  {
    try
    {
      this.DataSource.BeginLoadData();
      string str = parameter.GetType().ToString();
      DataRow row = this.DataSource.NewRow();
      row[this._dataColumnMainGroup] = (object) mainGroup;
      row[this._dataColumnSubGroup] = (object) subGroup;
      row[this._dataColumnName] = (object) name;
      row[this._dataColumnType] = (object) str;
      if (str == "System.Int32" || str == "System.Boolean" || str == "System.String")
      {
        row[this._dataColumnValue] = (object) parameter.ToString();
      }
      else
      {
        XmlSerializer xmlSerializer = new XmlSerializer(parameter.GetType());
        MemoryStream memoryStream1 = new MemoryStream();
        MemoryStream memoryStream2 = memoryStream1;
        object o = parameter;
        xmlSerializer.Serialize((Stream) memoryStream2, o);
        memoryStream1.Position = 0L;
        row[this._dataColumnValue] = (object) Encoding.Default.GetString(memoryStream1.ToArray()).Replace("\r\n", " ");
      }
      this.DataSource.Rows.Add(row);
      this.DataSource.EndLoadData();
      this.InvokeSettingsChanged(mainGroup, subGroup, name, parameter);
      return !save || this.SaveToFile();
    }
    catch (Exception ex)
    {
      InternalError.PutError(InternalErrorStruct.ErrorType.Error, ZennoLab_GlobalStringResources.добавление_настройки_ + name, ex.Message, ZennoLab_GlobalStringResources.менеджер_настроек);
      return false;
    }
  }

  public void Bind<T>(
    BaseEdit control,
    string mainGroup,
    string subGroup,
    string name,
    object defaultValue = null)
  {
    bool ignoreEvents = false;
    if (control == null)
      return;
    try
    {
      control.EditValue = (object) this.ReadSetting<T>(mainGroup, subGroup, name, defaultValue);
    }
    catch (Exception ex)
    {
      control.EditValue = defaultValue;
    }
    this.SubscribeSettingChanged(mainGroup, subGroup, name, (EventHandler<SettingsDataEventArgs>) ((o, e) => control.InvokeSelf((Action) (() =>
    {
      try
      {
        ignoreEvents = true;
        control.EditValue = e.Value;
      }
      finally
      {
        ignoreEvents = false;
      }
    }))));
    if (control is CheckEdit)
    {
      control.EditValueChanged += (EventHandler) ((o, e) =>
      {
        if (ignoreEvents)
          return;
        this.WriteSetting(mainGroup, subGroup, name, control.EditValue);
      });
    }
    else
    {
      SpinEdit spinEdit = control as SpinEdit;
      if (spinEdit != null)
        control.EditValueChanged += (EventHandler) ((o, e) =>
        {
          if (ignoreEvents)
            return;
          this.WriteSetting(mainGroup, subGroup, name, (object) (int) spinEdit.Value);
        });
      else
        control.LostFocus += (EventHandler) ((o, e) =>
        {
          if (ignoreEvents)
            return;
          this.WriteSetting(mainGroup, subGroup, name, control.EditValue);
        });
    }
  }

  private void InvokeSettingsChanged(string mainGroup, string subGroup, string name, object value)
  {
    try
    {
      (string, string, string) key = (mainGroup, subGroup, name);
      List<EventHandler<SettingsDataEventArgs>> source = (List<EventHandler<SettingsDataEventArgs>>) null;
      if (this.SettingsChanged == null && !this._subscribes.TryGetValue(key, out source))
        return;
      List<EventHandler<SettingsDataEventArgs>> copyList = source != null ? source.ToList<EventHandler<SettingsDataEventArgs>>() : (List<EventHandler<SettingsDataEventArgs>>) null;
      Task.Run((Action) (() =>
      {
        if (copyList != null)
        {
          foreach (EventHandler<SettingsDataEventArgs> eventHandler in copyList)
          {
            try
            {
              if (eventHandler != null)
                eventHandler((object) this, new SettingsDataEventArgs(mainGroup, subGroup, name, value));
            }
            catch (Exception ex)
            {
              SettingsDataStructure._log.Trace(ex, "Invoke Settings Changed into foreach: " + name);
            }
          }
        }
        try
        {
          this.OnSettingsChanged(new SettingsDataEventArgs(mainGroup, subGroup, name, value));
        }
        catch (Exception ex)
        {
          SettingsDataStructure._log.Trace(ex, "Invoke OnSettingsChanged");
        }
      })).ConfigureAwait(false);
    }
    catch (Exception ex)
    {
      SettingsDataStructure._log.Trace(ex, "Invoke Settings Changed: " + name);
    }
  }

  public void SubscribeSettingChanged(
    string mainGroup,
    string subGroup,
    string name,
    EventHandler<SettingsDataEventArgs> handler)
  {
    (string, string, string) valueTuple = (mainGroup, subGroup, name);
    ConcurrentDictionary<(string, string, string), List<EventHandler<SettingsDataEventArgs>>> subscribes = this._subscribes;
    (string, string, string) key = valueTuple;
    List<EventHandler<SettingsDataEventArgs>> addValue = new List<EventHandler<SettingsDataEventArgs>>();
    addValue.Add(handler);
    Func<(string, string, string), List<EventHandler<SettingsDataEventArgs>>, List<EventHandler<SettingsDataEventArgs>>> updateValueFactory = (Func<(string, string, string), List<EventHandler<SettingsDataEventArgs>>, List<EventHandler<SettingsDataEventArgs>>>) ((s, list) =>
    {
      list.Add(handler);
      return list;
    });
    subscribes.AddOrUpdate(key, addValue, updateValueFactory);
  }

  public void UnsubscribeSettingChanged(
    string mainGroup,
    string subGroup,
    string name,
    EventHandler<SettingsDataEventArgs> handler)
  {
    List<EventHandler<SettingsDataEventArgs>> eventHandlerList;
    if (!this._subscribes.TryGetValue((mainGroup, subGroup, name), out eventHandlerList))
      return;
    eventHandlerList.Remove(handler);
  }

  protected virtual void OnSettingsChanged(SettingsDataEventArgs e)
  {
    EventHandler<SettingsDataEventArgs> settingsChanged = this.SettingsChanged;
    if (settingsChanged == null)
      return;
    settingsChanged((object) this, e);
  }

  private void TrackCurrentFile()
  {
    this._fileSystemWatcher = this.FileName != null ? new FileSystemWatcher(Path.GetDirectoryName(this.FileName), Path.GetFileName(this.FileName))
    {
      NotifyFilter = NotifyFilters.LastWrite,
      IncludeSubdirectories = false,
      EnableRaisingEvents = true
    } : throw new Exception("cannot TrackCurrentFile, because it's name is null");
    this._fileSystemWatcher.Changed += new FileSystemEventHandler(this.fileChanged);
  }

  private void fileChanged(object sender, FileSystemEventArgs e)
  {
    try
    {
      this._fileSystemWatcher.EnableRaisingEvents = false;
      lock (this._readerWriterLock)
        this.LoadFromFile(true);
    }
    finally
    {
      this._fileSystemWatcher.EnableRaisingEvents = true;
    }
  }
}
