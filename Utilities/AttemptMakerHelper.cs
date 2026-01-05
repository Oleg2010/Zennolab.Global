// Decompiled with JetBrains decompiler
// Type: Global.Utilities.AttemptMakerHelper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using NLog;
using System;
using System.Threading;

#nullable disable
namespace Global.Utilities;

public static class AttemptMakerHelper
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();

  public static T AttemptAction<T>(Func<T> actionToMake, Action actionWhenFailed = null, int attempts = 10)
  {
    if (actionWhenFailed == null)
      actionWhenFailed = (Action) (() => Thread.Sleep(500));
    for (int index = 0; index < attempts; ++index)
    {
      try
      {
        return actionToMake();
      }
      catch
      {
        if (index == attempts - 1)
        {
          AttemptMakerHelper._log.Trace("AttemptAction finally failed");
          throw;
        }
        try
        {
          actionWhenFailed();
        }
        catch (Exception ex)
        {
          AttemptMakerHelper._log.Debug(ex, "exception when invoking actionWhenFailed");
        }
      }
    }
    throw new Exception("AttemptAction somehow got to this line");
  }

  public static void AttemptAction(Action actionToMake, Action actionWhenFailed = null, int attempts = 10)
  {
    AttemptMakerHelper.AttemptAction<bool>((Func<bool>) (() =>
    {
      actionToMake();
      return true;
    }), actionWhenFailed, attempts);
  }
}
