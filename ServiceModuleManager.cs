// Decompiled with JetBrains decompiler
// Type: Global.ServiceModuleManager
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;

#nullable disable
namespace Global;

public class ServiceModuleManager
{
  private static readonly Lazy<ServiceModuleManager> _instance = new Lazy<ServiceModuleManager>((Func<ServiceModuleManager>) (() => new ServiceModuleManager()));
  private static readonly Hashtable _modules = new Hashtable();

  protected ServiceModuleManager()
  {
  }

  public static ServiceModuleManager Instance => ServiceModuleManager._instance.Value;

  public async Task<T> CreateServiceAsync<T>(string dllName, string dirPath = null) where T : class
  {
    return await Task.Run<T>((Func<T>) (() => this.CreateService<T>(dllName, dirPath)));
  }

  public T CreateService<T>(string dllName, string dirPath = null) where T : class
  {
    Type type1 = typeof (T);
    bool flag;
    lock (ServiceModuleManager._modules)
      flag = ServiceModuleManager._modules.ContainsKey((object) dllName);
    if (flag)
    {
      Assembly module;
      lock (ServiceModuleManager._modules)
        module = (Assembly) ServiceModuleManager._modules[(object) dllName];
      foreach (Type type2 in module.GetTypes())
      {
        try
        {
          if (type1.IsAssignableFrom(type2))
            return (T) Activator.CreateInstance(type2);
        }
        catch
        {
        }
      }
    }
    else
    {
      string path;
      try
      {
        if (string.IsNullOrEmpty(dirPath))
        {
          Assembly assembly = Assembly.GetEntryAssembly();
          if ((object) assembly == null)
            assembly = Assembly.GetExecutingAssembly();
          dirPath = Path.GetDirectoryName(assembly.Location);
        }
        path = string.IsNullOrEmpty(dirPath) ? dllName : Path.Combine(dirPath, dllName);
      }
      catch (Exception ex)
      {
        return default (T);
      }
      if (path.Contains("Proxifier"))
        return default (T);
      Assembly assembly1 = Assembly.LoadFile(path);
      foreach (Type type3 in assembly1.GetTypes())
      {
        try
        {
          if (type1.IsAssignableFrom(type3))
          {
            object instance = Activator.CreateInstance(type3);
            lock (ServiceModuleManager._modules)
            {
              if (!ServiceModuleManager._modules.ContainsKey((object) dllName))
                ServiceModuleManager._modules.Add((object) dllName, (object) assembly1);
            }
            return (T) instance;
          }
        }
        catch
        {
        }
      }
    }
    return default (T);
  }
}
