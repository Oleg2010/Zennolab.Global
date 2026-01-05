// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Utilities.EnumValue`1
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.ZennoLab.Json.Utilities;

internal class EnumValue<T> where T : struct
{
  private readonly string _name;
  private readonly T _value;

  public string Name => this._name;

  public T Value => this._value;

  public EnumValue(string name, T value)
  {
    this._name = name;
    this._value = value;
  }
}
