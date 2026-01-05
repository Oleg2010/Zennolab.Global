// Decompiled with JetBrains decompiler
// Type: Global.Args.InstanceStartParamsWithArgsEventArgs
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.Args;

public class InstanceStartParamsWithArgsEventArgs : InstanceStartParamsEventArgs
{
  public string CmdArguments { get; set; }

  public string SpecialArguments { get; set; }

  public bool UsePrevBrowserArguments { get; set; }

  public bool ConvertProfileFolder { get; set; }
}
