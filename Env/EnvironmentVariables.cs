// Decompiled with JetBrains decompiler
// Type: Global.Env.EnvironmentVariables
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Threading.Tasks;

#nullable disable
namespace Global.Env;

public static class EnvironmentVariables
{
  public static string ZennoPosterDllPath
  {
    get => EnvironmentVariables.GetEnvironmentVariable(nameof (ZennoPosterDllPath));
  }

  public static string ZennoPosterCurrentPath
  {
    get => EnvironmentVariables.GetEnvironmentVariable(nameof (ZennoPosterCurrentPath));
  }

  public static void SetZennoPosterDllPath(
    string value,
    EnvironmentVariableTarget target = EnvironmentVariableTarget.Process,
    bool ignoreException = true)
  {
    EnvironmentVariables.SetEnvironmenVariableIfRequired("ZennoPosterDllPath", value, target, ignoreException);
  }

  public static void SetZennoPosterCurrentPath(
    string value,
    EnvironmentVariableTarget target = EnvironmentVariableTarget.User,
    bool ignoreException = true)
  {
    EnvironmentVariables.SetEnvironmenVariableIfRequired("ZennoPosterCurrentPath", value, target, ignoreException);
  }

  private static string GetEnvironmentVariable(string variable)
  {
    string environmentVariable1 = Environment.GetEnvironmentVariable(variable, EnvironmentVariableTarget.Process);
    if (!string.IsNullOrWhiteSpace(environmentVariable1))
      return environmentVariable1;
    string environmentVariable2 = Environment.GetEnvironmentVariable(variable, EnvironmentVariableTarget.User);
    return !string.IsNullOrWhiteSpace(environmentVariable2) ? environmentVariable2 : Environment.GetEnvironmentVariable(variable, EnvironmentVariableTarget.Machine);
  }

  private static string GetEnvironmentVariable(
    string variable,
    EnvironmentVariableTarget target,
    bool ignoreException)
  {
    string environmentVariable = (string) null;
    try
    {
      environmentVariable = Environment.GetEnvironmentVariable(variable, target);
    }
    catch
    {
      if (!ignoreException)
        throw;
    }
    return environmentVariable;
  }

  private static void SetEnvironmentVariable(
    string variable,
    string value,
    EnvironmentVariableTarget target,
    bool ignoreException)
  {
    try
    {
      Environment.SetEnvironmentVariable(variable, value, target);
    }
    catch
    {
      if (ignoreException)
        return;
      throw;
    }
  }

  private static void SetEnvironmenVariableIfRequired(
    string variable,
    string value,
    EnvironmentVariableTarget target,
    bool ignoreException)
  {
    try
    {
      if (EnvironmentVariables.GetEnvironmentVariable(variable, target, ignoreException) == value)
        return;
      EnvironmentVariables.SetEnvironmentVariable(variable, value, target, ignoreException);
    }
    catch
    {
      if (ignoreException)
        return;
      throw;
    }
  }

  private static void SetEnvironmenVariablesIfRequired(
    List<EnvironmentVariable> variables,
    bool ignoreException)
  {
    try
    {
      foreach (EnvironmentVariable variable in variables)
        EnvironmentVariables.SetEnvironmenVariableIfRequired(variable.Name, variable.Value, variable.Target, ignoreException);
    }
    catch
    {
      if (ignoreException)
        return;
      throw;
    }
  }

  private static Task SetEnvironmenVariablesIfRequiredAsync(
    List<EnvironmentVariable> variables,
    bool ignoreException)
  {
    return Task.Factory.StartNew((Action) (() => EnvironmentVariables.SetEnvironmenVariablesIfRequired(variables, ignoreException)));
  }

  private static Task SetEnvironmenVariableIfRequiredAsync(
    string variable,
    string value,
    EnvironmentVariableTarget target,
    bool ignoreException)
  {
    return EnvironmentVariables.SetEnvironmenVariablesIfRequiredAsync(new List<EnvironmentVariable>()
    {
      new EnvironmentVariable(variable, value, target)
    }, ignoreException);
  }

  public class VarNames
  {
    public const string ZENNOPOSTER_DLL_PATH = "ZennoPosterDllPath";
    public const string ZENNOPOSTER_CURRENT_PATH = "ZennoPosterCurrentPath";
  }
}
