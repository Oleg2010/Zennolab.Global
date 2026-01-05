// Decompiled with JetBrains decompiler
// Type: Global.SimpleStorage
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ZennoLab.LogLibrary;

#nullable disable
namespace Global;

public static class SimpleStorage
{
  private static readonly Dictionary<string, SimpleDS> _data = new Dictionary<string, SimpleDS>();

  public static string ProgramPrefix { get; set; }

  public static string GetVariable(string key)
  {
    lock (SimpleStorage._data)
    {
      key += "_variable";
      return SimpleStorage.GetValueFromStorage(key);
    }
  }

  public static void SetVariable(string key, string value)
  {
    lock (SimpleStorage._data)
    {
      key += "_variable";
      SimpleStorage.SetValueToGlobalStorageVariable(key, value);
    }
  }

  public static string GetCounter(string key)
  {
    lock (SimpleStorage._data)
    {
      key += "_counter";
      return SimpleStorage.GetValueFromStorage(key);
    }
  }

  public static void SetCounter(string key, string value)
  {
    lock (SimpleStorage._data)
    {
      key += "_counter";
      SimpleStorage.SetValueToGlobalStorageVariable(key, value);
    }
  }

  public static string AddCounter(string key, double value)
  {
    try
    {
      lock (SimpleStorage._data)
      {
        key += "_counter";
        string str = (Convert.ToDouble(SimpleStorage.GetValueFromStorage(key)) + value).ToString();
        SimpleStorage.SetValueToGlobalStorageVariable(key, str);
        return str;
      }
    }
    catch (Exception ex)
    {
      InternalError.PutError(InternalErrorStruct.ErrorType.Error, "Add counter", ex.Message, "ZennoPoster");
      return "Error: " + ex.Message;
    }
  }

  public static string MultipleCounter(string key, double value)
  {
    try
    {
      lock (SimpleStorage._data)
      {
        key += "_counter";
        string str = (Convert.ToDouble(SimpleStorage.GetValueFromStorage(key)) * value).ToString();
        SimpleStorage.SetValueToGlobalStorageVariable(key, str);
        return str;
      }
    }
    catch (Exception ex)
    {
      InternalError.PutError(InternalErrorStruct.ErrorType.Error, "Add counter", ex.Message, "ZennoPoster");
      return "Error: " + ex.Message;
    }
  }

  public static void Save()
  {
    lock (SimpleStorage._data)
    {
      try
      {
        DateTime now = DateTime.Now;
        Dictionary<string, SimpleDS> dictionary = SimpleStorage._data.Keys.Where<string>((Func<string, bool>) (q => SimpleStorage._data[q].Date < now)).ToDictionary<string, string, SimpleDS>((Func<string, string>) (q => q), (Func<string, SimpleDS>) (q => SimpleStorage._data[q]));
        foreach (string key in dictionary.Keys)
        {
          try
          {
            File.WriteAllText(string.Format("{0}\\Logs\\GS\\{2}\\{1}.data", (object) Variables.StartupPath, (object) key, (object) SimpleStorage.ProgramPrefix), dictionary[key].Value);
          }
          catch (Exception ex)
          {
            InternalError.PutError(InternalErrorStruct.ErrorType.Warning, "Global Storage", ex.Message, "ZennoPoster");
          }
        }
      }
      catch (Exception ex)
      {
        InternalError.PutError(InternalErrorStruct.ErrorType.Warning, "Global Storage", ex.Message, "ZennoPoster");
      }
    }
  }

  private static string GetValueFromStorage(string key)
  {
    try
    {
      if (SimpleStorage._data.ContainsKey(key))
        return SimpleStorage._data[key].Value;
      string path = string.Format("{0}\\Logs\\GS\\{2}\\{1}.data", (object) Variables.StartupPath, (object) key, (object) SimpleStorage.ProgramPrefix);
      if (!File.Exists(path))
        return string.Empty;
      SimpleStorage._data.Add(key, new SimpleDS()
      {
        Date = DateTime.Now.AddYears(10),
        _key = key,
        Value = File.ReadAllText(path)
      });
      return SimpleStorage._data[key].Value;
    }
    catch (Exception ex)
    {
      InternalError.PutError(InternalErrorStruct.ErrorType.Warning, "Global Storage", ex.Message, "ZennoPoster");
      return string.Empty;
    }
  }

  private static void SetValueToGlobalStorageVariable(string key, string value)
  {
    try
    {
      if (SimpleStorage._data.ContainsKey(key))
        SimpleStorage._data[key] = new SimpleDS()
        {
          Date = DateTime.Now,
          _key = key,
          Value = value
        };
      else
        SimpleStorage._data.Add(key, new SimpleDS()
        {
          Date = DateTime.Now,
          _key = key,
          Value = value
        });
    }
    catch (Exception ex)
    {
      InternalError.PutError(InternalErrorStruct.ErrorType.Warning, "Global Storage", ex.Message, "ZennoPoster");
    }
  }

  public static void DeleteValueFromGlobalStorage(string key)
  {
    lock (SimpleStorage._data)
    {
      try
      {
        if (!SimpleStorage._data.ContainsKey(key))
          return;
        SimpleStorage._data.Remove(key);
        string path = string.Format("{0}\\Logs\\GS\\{2}\\{1}.data", (object) Variables.StartupPath, (object) key, (object) SimpleStorage.ProgramPrefix);
        if (!File.Exists(path))
          return;
        File.Delete(path);
      }
      catch (Exception ex)
      {
        InternalError.PutError(InternalErrorStruct.ErrorType.Warning, "Global Storage", ex.Message, "ZennoPoster");
      }
    }
  }

  public static void TryToLoadAllStorage()
  {
    try
    {
      foreach (string file in Directory.GetFiles($"{Variables.StartupPath}\\Logs\\GS\\{SimpleStorage.ProgramPrefix}", "*.data"))
      {
        FileInfo fileInfo = new FileInfo(file);
        string key = fileInfo.Name.Replace(fileInfo.Extension, "");
        if (!SimpleStorage._data.ContainsKey(key))
          SimpleStorage._data.Add(key, new SimpleDS()
          {
            Date = DateTime.Now.AddYears(10),
            _key = key,
            Value = File.ReadAllText(file)
          });
      }
    }
    catch (Exception ex)
    {
      InternalError.PutError(InternalErrorStruct.ErrorType.Warning, "Global Storage", ex.Message, "ZennoPoster");
    }
  }

  public static List<SimpleDS> DataSource
  {
    get
    {
      lock (SimpleStorage._data)
        return new List<SimpleDS>((IEnumerable<SimpleDS>) SimpleStorage._data.Values.ToArray<SimpleDS>());
    }
  }

  public static List<SimpleDS> DataSourceVariables
  {
    get
    {
      lock (SimpleStorage._data)
        return new List<SimpleDS>(SimpleStorage._data.Where<KeyValuePair<string, SimpleDS>>((Func<KeyValuePair<string, SimpleDS>, bool>) (q => q.Value.Category == "Variable")).Select<KeyValuePair<string, SimpleDS>, SimpleDS>((Func<KeyValuePair<string, SimpleDS>, SimpleDS>) (q => q.Value)));
    }
  }

  public static List<SimpleDS> DataSourceCounters
  {
    get
    {
      lock (SimpleStorage._data)
        return new List<SimpleDS>(SimpleStorage._data.Where<KeyValuePair<string, SimpleDS>>((Func<KeyValuePair<string, SimpleDS>, bool>) (q => q.Value.Category == "Counter")).Select<KeyValuePair<string, SimpleDS>, SimpleDS>((Func<KeyValuePair<string, SimpleDS>, SimpleDS>) (q => q.Value)));
    }
  }
}
