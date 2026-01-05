// Decompiled with JetBrains decompiler
// Type: Global.Fake.FakeProjectModel
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using ZennoLab.InterfacesLibrary.Enums.Log;
using ZennoLab.InterfacesLibrary.ProjectModel;
using ZennoLab.InterfacesLibrary.ProjectModel.Collections;
using ZennoLab.LogLibrary;

#nullable disable
namespace Global.Fake;

[Serializable]
public class FakeProjectModel : MarshalByRefObject, IZennoPosterProjectModel
{
  private readonly FakeLocalVariables _vars = new FakeLocalVariables();

  public string Directory => "FakeProjectDirectory";

  public string Path => this.Directory + "\\";

  public string PluginDirectory => "FakePluginDirectory";

  public string PluginPath => this.PluginDirectory + "\\";

  public ILocalVariables Variables => (ILocalVariables) this._vars;

  public IGlobalVariables GlobalVariables => throw new NotImplementedException();

  public ILists Lists => throw new NotImplementedException();

  public string Name => "FakeName";

  public ITables Tables => throw new NotImplementedException();

  public IGoogleSpreadsheets GoogleSpreadsheets => throw new NotImplementedException();

  public IProfile Profile => throw new NotImplementedException();

  public string ProxyRules => "FakeProxyRules";

  public string GetProxy() => "FakeProxy";

  public void SetProxy(string proxy)
  {
  }

  public IContext Context => throw new NotImplementedException();

  public string TaskId => throw new NotImplementedException();

  public void SendToLog(string message, LogType type)
  {
    this.SendToLog(message, "", type, false, LogColor.Default);
  }

  public void SendToLog(string message, LogType type, bool showInPoster)
  {
    this.SendToLog(message, "", type, showInPoster, LogColor.Default);
  }

  public void SendToLog(string message, LogType type, bool showInPoster, LogColor color)
  {
    this.SendToLog(message, "", type, showInPoster, color);
  }

  public void SendToLog(string message, string way, LogType type)
  {
    this.SendToLog(message, way, type, false, LogColor.Default);
  }

  public void SendToLog(string message, string way, LogType type, bool showInPoster)
  {
    this.SendToLog(message, way, type, showInPoster, LogColor.Default);
  }

  public void SendToLog(
    string message,
    string way,
    LogType type,
    bool showInPoster,
    LogColor color)
  {
    InternalError.PutError(InternalErrorStruct.GetErrorType(type), way, message, color: color);
  }

  public void SendWarningToLog(string message, bool showInPoster = false)
  {
    InternalError.PutError(InternalErrorStruct.ErrorType.Warning, "", message);
  }

  public void SendErrorToLog(string message, bool showInPoster = false)
  {
    InternalError.PutError(InternalErrorStruct.ErrorType.Error, "", message);
  }

  public void SendInfoToLog(string message, bool showInPoster = false)
  {
    InternalError.PutError(InternalErrorStruct.ErrorType.Message, "", message);
  }

  public void SendWarningToLog(string message, string way, bool showInPoster = false)
  {
    InternalError.PutError(InternalErrorStruct.ErrorType.Warning, way, message);
  }

  public void SendErrorToLog(string message, string way, bool showInPoster = false)
  {
    InternalError.PutError(InternalErrorStruct.ErrorType.Error, way, message);
  }

  public void SendInfoToLog(string message, string way, bool showInPoster = false)
  {
    InternalError.PutError(InternalErrorStruct.ErrorType.Message, way, message);
  }

  public LastError GetLastError() => throw new NotImplementedException();

  public bool ExecuteProject(
    string pathToProject,
    IEnumerable<Tuple<string, string>> varibleMapping,
    bool mapOnBadExist,
    bool passProjectContext,
    bool useBrowser = false)
  {
    throw new NotImplementedException();
  }

  public ILogOptions LogOptions => throw new NotImplementedException();

  public string ExecuteMacro(string text) => throw new NotImplementedException();

  public string LastErrorComment
  {
    get => throw new NotImplementedException();
    set => throw new NotImplementedException();
  }

  public string BrowserProfileFolder
  {
    get => throw new NotImplementedException();
    set => throw new NotImplementedException();
  }

  public string ZennoBrowserProfileId
  {
    get => throw new NotImplementedException();
    set => throw new NotImplementedException();
  }

  public string ZennoBrowserProfileContainerId
  {
    get => throw new NotImplementedException();
    set => throw new NotImplementedException();
  }

  public string LastExecutedActionId => throw new NotImplementedException();

  public long LastExecutedActionElapsedTime => throw new NotImplementedException();

  public object Json => throw new NotImplementedException();

  public object Xml => throw new NotImplementedException();

  public IProjectEnvironment Environment => throw new NotImplementedException();
}
