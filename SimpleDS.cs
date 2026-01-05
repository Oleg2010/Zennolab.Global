// Decompiled with JetBrains decompiler
// Type: Global.SimpleDS
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global;

public class SimpleDS
{
  internal string _key;
  internal string _value = string.Empty;

  public string Key
  {
    get => this._key.Replace("_variable", "").Replace("_counter", "");
    set
    {
      if (this._key.EndsWith("_variable"))
        this._key = value + "_variable";
      if (!this._key.EndsWith("_counter"))
        return;
      this._key = value + "_counter";
    }
  }

  public string GetInternalKey() => this._key;

  public string Value
  {
    get => this._value;
    set
    {
      if (this._key.EndsWith("_counter"))
      {
        try
        {
          Convert.ToDouble(value);
          this._value = value;
        }
        catch (Exception ex)
        {
        }
      }
      else
        this._value = value;
    }
  }

  internal DateTime Date { get; set; }

  internal string Category
  {
    get
    {
      if (this._key.EndsWith("_variable"))
        return "Variable";
      return !this._key.EndsWith("_counter") ? string.Empty : "Counter";
    }
  }
}
