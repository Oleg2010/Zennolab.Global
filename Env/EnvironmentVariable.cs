// Decompiled with JetBrains decompiler
// Type: Global.Env.EnvironmentVariable
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.Env;

public class EnvironmentVariable
{
  public string Name { get; }

  public string Value { get; }

  public EnvironmentVariableTarget Target { get; }

  public EnvironmentVariable(string name, string value, EnvironmentVariableTarget target)
  {
    this.Name = name;
    this.Value = value;
    this.Target = target;
  }
}
