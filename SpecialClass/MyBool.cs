// Decompiled with JetBrains decompiler
// Type: Global.SpecialClass.MyBool
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.SpecialClass;

[Serializable]
public class MyBool
{
  private bool _value;

  public MyBool() => this._value = false;

  public MyBool(bool value) => this._value = value;

  public void Reverse()
  {
    lock (this)
      this._value = !this._value;
  }

  public bool GetValue()
  {
    lock (this)
      return this._value;
  }

  public void SetValue(bool value)
  {
    lock (this)
      this._value = value;
  }
}
