// Decompiled with JetBrains decompiler
// Type: Global.WinApi.SECURITY_DESCRIPTOR
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.WinApi;

public struct SECURITY_DESCRIPTOR
{
  public byte Revision;
  public byte Sbz1;
  public ushort Control;
  public uint Owner;
  public uint Group;
  public uint Sacl;
  public uint Dacl;
  public byte[] data;
}
