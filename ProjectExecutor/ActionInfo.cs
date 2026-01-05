// Decompiled with JetBrains decompiler
// Type: Global.ProjectExecutor.ActionInfo
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Global.ProjectExecutor;

public class ActionInfo
{
  private Stopwatch _stopwatch;

  public string ActionId { get; private set; }

  public string ActionGroupId { get; private set; }

  public bool IsProducedWarning { get; private set; }

  public bool IsNotNecessarily { get; private set; }

  public bool IsProducedError { get; private set; }

  public string Comment { get; private set; }

  public string UserText { get; set; }

  public string Output1 { get; private set; }

  public string Output2 { get; private set; }

  public string[] ElementFinder { get; private set; }

  public string[] IntelliSearchElementFinder { get; private set; }

  public string[] XPathFinder { get; set; }

  public string[] RawCoordinatesFinder { get; set; }

  public SortedList<string, string> Results { get; private set; }

  public ActionInfo(
    string actionId,
    string actionGroupId,
    bool isProducedWarning,
    bool isNotNecessarily,
    bool isProducedError,
    string comment,
    string userText,
    string output1 = null,
    string output2 = null,
    string[] elementFinder = null,
    string[] intelliSearchElementFinder = null,
    SortedList<string, string> results = null)
  {
    this.ActionId = actionId;
    this.ActionGroupId = actionGroupId;
    this.IsProducedWarning = isProducedWarning;
    this.IsNotNecessarily = isNotNecessarily;
    this.IsProducedError = isProducedError;
    this.Comment = comment;
    this.UserText = userText;
    this.Output1 = output1;
    this.Output2 = output2;
    this.ElementFinder = elementFinder;
    this.IntelliSearchElementFinder = intelliSearchElementFinder;
    this.Results = results;
  }

  public void StartStopwatch()
  {
    try
    {
      this._stopwatch = new Stopwatch();
      this._stopwatch.Start();
    }
    catch
    {
    }
  }

  public long StopStopwatch()
  {
    if (this._stopwatch == null)
      return 0;
    try
    {
      if (this._stopwatch.IsRunning)
        this._stopwatch.Stop();
      return this._stopwatch.ElapsedMilliseconds;
    }
    catch
    {
      return 0;
    }
  }
}
