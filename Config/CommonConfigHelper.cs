// Decompiled with JetBrains decompiler
// Type: Global.Config.CommonConfigHelper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Newtonsoft.Json;
using System;
using System.Diagnostics;

#nullable disable
namespace Global.Config;

public static class CommonConfigHelper
{
  private const string COMMON_CONFIG_KEY = "ZlCommonConfig";

  public static void ReadConfigFromEnvironment()
  {
    string environmentVariable = Environment.GetEnvironmentVariable("ZlCommonConfig");
    CommonConfig.Instance = !string.IsNullOrWhiteSpace(environmentVariable) ? JsonConvert.DeserializeObject<CommonConfig>(environmentVariable) : throw new Exception("CommonConfig was not found in env");
  }

  public static void WriteConfigIntoEnvironment(ProcessStartInfo processStartInfo)
  {
    lock (processStartInfo.EnvironmentVariables)
    {
      if (processStartInfo.EnvironmentVariables.ContainsKey("ZlCommonConfig"))
        return;
      processStartInfo.EnvironmentVariables.Add("ZlCommonConfig", JsonConvert.SerializeObject((object) CommonConfig.Instance));
    }
  }
}
