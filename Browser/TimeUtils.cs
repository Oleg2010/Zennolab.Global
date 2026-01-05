// Decompiled with JetBrains decompiler
// Type: Global.Browser.TimeUtils
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.Browser;

public class TimeUtils
{
  protected static readonly DateTime _utcLinuxStartEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

  public static DateTime FromSecondsSinceEpoch(double time)
  {
    DateTime dateTime = TimeUtils._utcLinuxStartEpoch;
    dateTime = dateTime.AddSeconds(time);
    return dateTime.ToLocalTime();
  }

  public static double ToSecondsSinceEpoch(DateTime time)
  {
    return (time.ToUniversalTime() - TimeUtils._utcLinuxStartEpoch).TotalSeconds;
  }
}
