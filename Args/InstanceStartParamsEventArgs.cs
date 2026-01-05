// Decompiled with JetBrains decompiler
// Type: Global.Args.InstanceStartParamsEventArgs
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using ZennoLab.InterfacesLibrary.Enums.Browser;

#nullable disable
namespace Global.Args;

public class InstanceStartParamsEventArgs : InstanceParamsEventArgs
{
  public BrowserType Type { get; set; }

  public bool UseProfile { get; set; }
}
