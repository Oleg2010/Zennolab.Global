// Decompiled with JetBrains decompiler
// Type: Global.WinApi.STANDARD_ACCESS_RIGHTS
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.WinApi;

public enum STANDARD_ACCESS_RIGHTS : uint
{
  DELETE = 65536, // 0x00010000
  READ_CONTROL = 131072, // 0x00020000
  WRITE_DAC = 262144, // 0x00040000
  WRITE_OWNER = 524288, // 0x00080000
  SYNCHRONIZE = 1048576, // 0x00100000
}
