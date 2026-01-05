// Decompiled with JetBrains decompiler
// Type: Global.SpecialClass.MyTriplet
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.SpecialClass;

[Serializable]
public class MyTriplet
{
  public object first;
  public object second;
  public object thrid;

  public MyTriplet(object first, object second, object thrid)
  {
    this.first = first;
    this.second = second;
    this.thrid = thrid;
  }
}
