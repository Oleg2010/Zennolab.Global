// Decompiled with JetBrains decompiler
// Type: Global.WinApi.SecurityInformation
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.WinApi;

public enum SecurityInformation : uint
{
  OWNER_SECURITY_INFORMATION = 1,
  GROUP_SECURITY_INFORMATION = 2,
  DACL_SECURITY_INFORMATION = 4,
  SACL_SECURITY_INFORMATION = 8,
  UNPROTECTED_SACL_SECURITY_INFORMATION = 268435456, // 0x10000000
  UNPROTECTED_DACL_SECURITY_INFORMATION = 536870912, // 0x20000000
  PROTECTED_SACL_SECURITY_INFORMATION = 1073741824, // 0x40000000
  PROTECTED_DACL_SECURITY_INFORMATION = 2147483648, // 0x80000000
}
