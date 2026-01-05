// Decompiled with JetBrains decompiler
// Type: Global.Browser.GeolocationInfo
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Reflection;

#nullable disable
namespace Global.Browser;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
[Serializable]
public class GeolocationInfo
{
  public bool Answer { get; set; }

  public double Longitude { get; set; }

  public double Latitude { get; set; }

  public double Accuracy { get; set; }

  public double Altitude { get; set; }

  public double AltitudeAccuracy { get; set; }

  public double Heading { get; set; }

  public double Speed { get; set; }
}
