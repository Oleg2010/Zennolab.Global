// Decompiled with JetBrains decompiler
// Type: Global.SpecialClass.MyInt
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.SpecialClass;

[Serializable]
public class MyInt
{
  public int value;

  public MyInt() => this.value = 0;

  public MyInt(int value) => this.value = value;

  public void Increment()
  {
    lock (this)
      ++this.value;
  }

  public void Decrement()
  {
    lock (this)
      --this.value;
  }

  public int GetValue()
  {
    lock (this)
      return this.value;
  }

  public void SetValue(int value)
  {
    lock (this)
      this.value = value;
  }
}
