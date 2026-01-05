// Decompiled with JetBrains decompiler
// Type: Global.Browser.AuthInfo
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Reflection;

#nullable disable
namespace Global.Browser;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
[Serializable]
public class AuthInfo
{
  public bool Answer { get; set; }

  public string Login { get; set; }

  public string Pass { get; set; }

  public string Message { get; set; }

  public string Title { get; set; }

  public string CheckMsg { get; set; }

  public bool CheckState { get; set; }
}
