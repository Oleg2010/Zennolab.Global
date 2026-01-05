// Decompiled with JetBrains decompiler
// Type: Global.InternetConnectionStateResult
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global;

public enum InternetConnectionStateResult
{
  INTERNET_CONNECTION_MODEM = 1,
  INTERNET_CONNECTION_LAN = 2,
  INTERNET_CONNECTION_PROXY = 4,
  INTERNET_CONNECTION_MODEM_BUSY = 8,
  INTERNET_RAS_INSTALLED = 16, // 0x00000010
  INTERNET_CONNECTION_OFFLINE = 32, // 0x00000020
  INTERNET_CONNECTION_CONFIGURED = 64, // 0x00000040
}
