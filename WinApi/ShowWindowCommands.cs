// Decompiled with JetBrains decompiler
// Type: Global.WinApi.ShowWindowCommands
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.WinApi;

public enum ShowWindowCommands : short
{
  Hide = 0,
  Normal = 1,
  ShowMinimized = 2,
  Maximize = 3,
  ShowMaximized = 3,
  ShowNoActivate = 4,
  Show = 5,
  Minimize = 6,
  ShowMinNoActive = 7,
  ShowNA = 8,
  Restore = 9,
  ShowDefault = 10, // 0x000A
  ForceMinimize = 11, // 0x000B
}
