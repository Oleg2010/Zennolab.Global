// Decompiled with JetBrains decompiler
// Type: Global.InternetConnectionState
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Runtime.InteropServices;
using System.Threading;

#nullable disable
namespace Global;

public static class InternetConnectionState
{
  private static Timer _timer;
  private static volatile bool _isConnected;
  private static volatile bool _isProc;

  [DllImport("wininet.dll")]
  private static extern bool InternetGetConnectedState(out int description, int reservedValue);

  public static void InitConnectionChecker()
  {
    InternetConnectionState._timer = new Timer(new TimerCallback(InternetConnectionState.TimerProc));
    InternetConnectionState._timer.Change(10000, 10000);
  }

  private static void TimerProc(object state)
  {
    if (InternetConnectionState._isProc)
      return;
    InternetConnectionState._isProc = true;
    try
    {
      InternetConnectionState._isConnected = InternetConnectionState.ValidateInternetConnection(out int _);
    }
    finally
    {
      InternetConnectionState._isProc = false;
    }
  }

  public static bool ValidateInternetConnection(out int desc)
  {
    desc = 0;
    try
    {
      return !GlobalSettings.Settings.ReadSetting<bool>("ZennoPoster", "Main", "CheckConnectivity", (object) true) || InternetConnectionState.InternetGetConnectedState(out desc, 0);
    }
    catch
    {
    }
    return true;
  }

  public static bool IsConnectedToTheInternet => InternetConnectionState._isConnected;
}
