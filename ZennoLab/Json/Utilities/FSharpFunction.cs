// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Utilities.FSharpFunction
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.ZennoLab.Json.Utilities;

internal class FSharpFunction
{
  private readonly object _instance;
  private readonly MethodCall<object, object> _invoker;

  public FSharpFunction(object instance, MethodCall<object, object> invoker)
  {
    this._instance = instance;
    this._invoker = invoker;
  }

  public object Invoke(params object[] args) => this._invoker(this._instance, args);
}
