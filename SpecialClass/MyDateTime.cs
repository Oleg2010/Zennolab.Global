// Decompiled with JetBrains decompiler
// Type: Global.SpecialClass.MyDateTime
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.SpecialClass;

[Serializable]
public class MyDateTime
{
  private DateTime value;

  public MyDateTime() => this.value = DateTime.Now;

  public MyDateTime(DateTime value) => this.value = value;

  public DateTime GetValue()
  {
    lock (this)
      return this.value;
  }

  public void AddTime(TimeSpan ts)
  {
    lock (this)
      this.value += ts;
  }

  public void SetValue(DateTime value)
  {
    lock (this)
      this.value = value;
  }
}
