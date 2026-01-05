// Decompiled with JetBrains decompiler
// Type: Global.SpecialClass.MyDouble
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.SpecialClass;

[Serializable]
public class MyDouble
{
  public double value;

  public MyDouble() => this.value = 0.0;

  public MyDouble(double value) => this.value = value;

  public double GetValue()
  {
    lock (this)
      return this.value;
  }

  public void SetValue(double value)
  {
    lock (this)
      this.value = value;
  }
}
