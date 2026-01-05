// Decompiled with JetBrains decompiler
// Type: Global.WcfHelpers.WcfHelper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.Helpers;
using Global.ZennoExtensions;
using NLog;
using System;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading;
using ZennoLab.InterfacesLibrary;

#nullable disable
namespace Global.WcfHelpers;

public static class WcfHelper
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();

  public static bool CreateHost(out ServiceHost host, HostInfo info)
  {
    return WcfHelper.CreateHost(out host, out NetNamedPipeBinding _, info);
  }

  public static bool CreateHost(
    out ServiceHost host,
    out NetNamedPipeBinding binding,
    HostInfo info)
  {
    WcfHelper._log.Trace("WcfHelper: CreateHost " + (info.HostAdresses.Length != 0 ? info.HostAdresses[0].AbsolutePath : "havent host uri"));
    host = (ServiceHost) null;
    binding = (NetNamedPipeBinding) null;
    bool host1 = true;
    try
    {
      System.Type hostType = info.HostType;
      object hostObj = info.HostObj;
      Uri[] hostAdresses = info.HostAdresses;
      System.Type endPointType = info.EndPointType;
      string[] endPointAdresses = info.EndPointAdresses;
      TimeSpan closeTimeout = info.CloseTimeout;
      TimeSpan receiveTimeout = info.ReceiveTimeout;
      TimeSpan sendTimeout = info.SendTimeout;
      host = hostObj != null ? new ServiceHost(hostObj, hostAdresses) : new ServiceHost(hostType, hostAdresses);
      int num1 = GlobalSettings.Settings.ReadSetting<int>("ZennoPoster", "Threads", "MaxBufferSize", (object) 10485760 /*0xA00000*/);
      int num2 = info.OverrideBufferSize ?? num1;
      binding = new NetNamedPipeBinding()
      {
        MaxConnections = info.MaxConnections,
        MaxBufferSize = num2,
        MaxBufferPoolSize = (long) num2,
        MaxReceivedMessageSize = (long) num2,
        ReaderQuotas = {
          MaxArrayLength = num2,
          MaxBytesPerRead = num2,
          MaxStringContentLength = num2,
          MaxNameTableCharCount = num2
        }
      };
      if (closeTimeout != new TimeSpan())
        binding.CloseTimeout = closeTimeout;
      if (receiveTimeout != new TimeSpan())
        binding.ReceiveTimeout = receiveTimeout;
      if (sendTimeout != new TimeSpan())
        binding.SendTimeout = sendTimeout;
      foreach (string address in endPointAdresses)
        host.AddServiceEndpoint(endPointType, (Binding) binding, address);
      host.Open();
    }
    catch (Exception ex)
    {
      host1 = false;
      WcfHelper.CloseHost(host);
      WcfHelper._log.Trace(ex, "Error in WcfHelper.CreateHost Type: {0}", new object[1]
      {
        (object) info.HostType
      });
    }
    return host1;
  }

  public static bool CreateChannel<TEndPointType>(
    out WcfKeeper<TEndPointType> keeper,
    ChannelInfo info,
    int? pid = null)
    where TEndPointType : class, IWcfService
  {
    return WcfHelper.CreateChannel<TEndPointType>(out keeper, out NetNamedPipeBinding _, out ChannelFactory<TEndPointType> _, info, pid);
  }

  public static bool Ping<TEndPointType>(string endPointAdress, int timeout = 3000) where TEndPointType : class, IWcfService
  {
    try
    {
      ChannelInfo info = new ChannelInfo()
      {
        EndPointAdress = endPointAdress,
        ConnectTriesCount = 1,
        TimeoutAliveCheck = new TimeSpan(0, 0, 0, 0, timeout),
        CloseTimeout = new TimeSpan(0, 0, 0, 0, timeout),
        ReceiveTimeout = new TimeSpan(0, 0, 0, 0, timeout),
        SendTimeout = new TimeSpan(0, 0, 0, 0, timeout)
      };
      WcfKeeper<TEndPointType> keeper;
      if (WcfHelper.CreateChannel<TEndPointType>(out keeper, info))
      {
        keeper.Close();
        return true;
      }
    }
    catch (Exception ex)
    {
      WcfHelper._log.Trace(ex, "WcfHelper: Ping");
    }
    return false;
  }

  public static bool CreateChannel<TEndPointType>(
    out WcfKeeper<TEndPointType> keeper,
    out NetNamedPipeBinding binding,
    out ChannelFactory<TEndPointType> pipeFactory,
    ChannelInfo info,
    int? pid = null)
    where TEndPointType : class, IWcfService
  {
    WcfHelper._log.Trace("WcfHelper: CreateChannel " + info.EndPointAdress);
    keeper = (WcfKeeper<TEndPointType>) null;
    binding = (NetNamedPipeBinding) null;
    pipeFactory = (ChannelFactory<TEndPointType>) null;
    bool channel = true;
    try
    {
      string endPointAdress = info.EndPointAdress;
      int connectTriesCount1 = info.ConnectTriesCount;
      int connectTriesCount2 = info.ConnectTriesCount;
      TimeSpan closeTimeout = info.CloseTimeout;
      TimeSpan receiveTimeout = info.ReceiveTimeout;
      TimeSpan sendTimeout = info.SendTimeout;
      TimeSpan operationTimeout = info.OperationTimeout;
      TimeSpan timeoutAliveCheck = info.TimeoutAliveCheck;
      object callbackObj = info.CallbackObj;
      int num = GlobalSettings.Settings.ReadSetting<int>("ZennoPoster", "Threads", "MaxBufferSize", (object) 10485760 /*0xA00000*/);
      binding = new NetNamedPipeBinding()
      {
        MaxConnections = info.MaxConnections,
        MaxBufferSize = num,
        MaxBufferPoolSize = (long) num,
        MaxReceivedMessageSize = (long) num,
        ReaderQuotas = {
          MaxArrayLength = num,
          MaxBytesPerRead = num,
          MaxStringContentLength = num,
          MaxNameTableCharCount = num
        }
      };
      if (closeTimeout != new TimeSpan())
        binding.CloseTimeout = closeTimeout;
      if (receiveTimeout != new TimeSpan())
        binding.ReceiveTimeout = receiveTimeout;
      if (sendTimeout != new TimeSpan())
        binding.SendTimeout = sendTimeout;
      while (connectTriesCount1 > 0)
      {
        WcfHelper._log.Trace("WcfHelper: Try to connect to channel, left attempts " + connectTriesCount1.ToString());
        try
        {
          pipeFactory = callbackObj == null ? new ChannelFactory<TEndPointType>((Binding) binding, new EndpointAddress(endPointAdress)) : (ChannelFactory<TEndPointType>) new DuplexChannelFactory<TEndPointType>(callbackObj, (Binding) binding, new EndpointAddress(endPointAdress));
          keeper = new WcfKeeper<TEndPointType>(pipeFactory.CreateChannel(), pipeFactory)
          {
            Info = new ChannelInfo()
            {
              EndPointAdress = endPointAdress,
              ConnectTriesCount = connectTriesCount2,
              CloseTimeout = closeTimeout,
              ReceiveTimeout = receiveTimeout,
              SendTimeout = sendTimeout,
              OperationTimeout = operationTimeout,
              TimeoutAliveCheck = info.TimeoutAliveCheck,
              TimeoutProcessStart = info.TimeoutProcessStart,
              MaxConnections = info.MaxConnections,
              CallbackObj = info.CallbackObj
            }
          };
          WcfKeeper<TEndPointType> wcfKeeper = keeper;
          Thread thread = new Thread((ThreadStart) (() =>
          {
            try
            {
              wcfKeeper.CheckAlive = false;
              wcfKeeper.Service.IsAlive();
              wcfKeeper.CheckAlive = true;
            }
            catch (Exception ex)
            {
              Thread.CurrentThread.Interrupt();
            }
          }))
          {
            Name = "WcfHelper.CreateChannel.TestThread"
          };
          bool flag = false;
          Stopwatch stopwatch = new Stopwatch();
          stopwatch.Start();
          thread.Start();
          if (!thread.Join(timeoutAliveCheck))
            thread.Interrupt();
          else
            flag = wcfKeeper.CheckAlive;
          wcfKeeper.CheckAlive = true;
          stopwatch.Stop();
          if (!flag)
            throw new TimeoutException($"Could not connect to the service at {endPointAdress}.");
          if (operationTimeout != new TimeSpan())
            ((IContextChannel) (object) keeper.Service).OperationTimeout = operationTimeout;
          WcfHelper._log.Trace("WcfHelper: Connection succesfull");
          break;
        }
        catch (Exception ex)
        {
          --connectTriesCount1;
          WcfHelper.CloseChannel<TEndPointType>(pipeFactory);
          if (keeper != null)
            keeper.Close();
          if (connectTriesCount1 <= 0)
            throw;
          WcfHelper._log.Trace("WcfHelper: Connection fail, try again");
          if (pid.HasValue)
            Process.GetProcessById(pid.Value);
          Thread.Sleep(1000);
        }
      }
    }
    catch (Exception ex)
    {
      channel = false;
      WcfHelper.CloseChannel<TEndPointType>(pipeFactory);
      if (keeper != null)
        keeper.Close();
      WcfHelper._log.Trace(ex, "Error in WcfHelper.CreateChannel<{0}>", new object[1]
      {
        (object) typeof (TEndPointType)
      });
    }
    return channel;
  }

  public static bool RunAndConnectService<TEndPointType>(
    out Process process,
    ProcessInfo startInfo,
    out WcfKeeper<TEndPointType> keeper,
    ChannelInfo channelInfo)
    where TEndPointType : class, IWcfService
  {
    TestLogger.WriteLine("RunAndConnectService<TEndPointType>");
    bool flag = WcfHelper.RunAndConnectService<TEndPointType>(out process, startInfo, out keeper, out NetNamedPipeBinding _, out ChannelFactory<TEndPointType> _, channelInfo);
    TestLogger.WriteLine($"RunAndConnectService<TEndPointType> return {flag}");
    return flag;
  }

  public static bool RunAndConnectService<TEndPointType>(
    out Process process,
    ProcessInfo startInfo,
    out WcfKeeper<TEndPointType> keeper,
    out NetNamedPipeBinding binding,
    out ChannelFactory<TEndPointType> pipeFactory,
    ChannelInfo channelInfo)
    where TEndPointType : class, IWcfService
  {
    TestLogger.WriteLine(nameof (RunAndConnectService));
    WcfHelper._log.Trace<string, string>("WcfHelper: Run {0} and ConnectService {1}", startInfo.ProcessStartInfo.FileName, channelInfo.EndPointAdress);
    process = (Process) null;
    keeper = (WcfKeeper<TEndPointType>) null;
    binding = (NetNamedPipeBinding) null;
    pipeFactory = (ChannelFactory<TEndPointType>) null;
    bool flag = true;
    try
    {
      int restartProcessCount = startInfo.RestartProcessCount;
      while (restartProcessCount > 0)
      {
        try
        {
          if (!WcfHelper.RunProcess(out process, startInfo.ProcessStartInfo, startInfo.StartProcessCount))
            throw new Exception($"Could not start process {startInfo.ProcessStartInfo.FileName}");
          Thread.Sleep(channelInfo.TimeoutProcessStart);
          int num1 = WcfHelper.CreateChannel<TEndPointType>(out keeper, out binding, out pipeFactory, channelInfo, new int?(process.Id)) ? 1 : 0;
          keeper.StartInfo = new ProcessInfo()
          {
            Pid = process.Id,
            Name = process.ProcessName,
            Priority = startInfo.Priority,
            StartProcessCount = startInfo.StartProcessCount,
            RestartProcessCount = startInfo.RestartProcessCount,
            ProcessStartInfo = startInfo.ProcessStartInfo,
            SearchByName = startInfo.SearchByName,
            RestartProcess = startInfo.RestartProcess
          };
          if (num1 == 0)
            throw new Exception($"Could not connect to process {startInfo.ProcessStartInfo.FileName}");
          ProcessPriorityClass? priority = startInfo.Priority;
          if (priority.HasValue)
          {
            priority = startInfo.Priority;
            if (priority.HasValue)
            {
              Process process1 = process;
              priority = startInfo.Priority;
              int num2 = (int) priority.Value;
              process1.PriorityClass = (ProcessPriorityClass) num2;
              break;
            }
            break;
          }
          break;
        }
        catch (Exception ex)
        {
          --restartProcessCount;
          WcfHelper._log.Trace(ex, "WcfHelper: Error in RunAndConnectService RestartProcessCount = {0}", new object[1]
          {
            (object) restartProcessCount
          });
          WcfHelper.ProcessKill(process);
          if (restartProcessCount <= 0)
            throw;
          Thread.Sleep(1000);
        }
      }
    }
    catch (Exception ex)
    {
      flag = false;
      WcfHelper._log.Trace(ex, "Error in WcfHelper.RunService<{0}>", new object[1]
      {
        (object) typeof (TEndPointType)
      });
    }
    TestLogger.WriteLine($"RunAndConnectService return {flag}");
    WcfHelper._log.Trace<string, string, bool>("WcfHelper: Run {0} and ConnectService {1} Result = {2}", startInfo.ProcessStartInfo.FileName, channelInfo.EndPointAdress, flag);
    return flag;
  }

  private static bool RunProcess(out Process process, ProcessStartInfo info, int startProcessCount)
  {
    WcfHelper._log.Trace("WcfHelper: RunProcess " + info.FileName);
    process = (Process) null;
    bool flag1 = true;
    try
    {
      bool flag2 = false;
      while (!flag2)
      {
        if (startProcessCount > 0)
        {
          WcfHelper._log.Trace("WcfHelper: Try to start process, left attempts " + startProcessCount.ToString());
          process = new Process() { StartInfo = info };
          flag2 = process.Start();
          if (!flag2)
          {
            WcfHelper._log.Trace("WcfHelper: Fail start process, try again");
            --startProcessCount;
            Thread.Sleep(1000);
          }
        }
        else
          break;
      }
    }
    catch (Exception ex)
    {
      flag1 = false;
      WcfHelper.ProcessKill(process);
      WcfHelper._log.Trace(ex, "Error in WcfHelper.RunProcess Path: {0}", new object[1]
      {
        (object) info.FileName
      });
    }
    return flag1;
  }

  private static void CloseHost(ServiceHost host)
  {
    try
    {
      WcfHelper._log.Trace("WcfHelper: CloseHost ");
      host?.Close();
    }
    catch (Exception ex)
    {
      WcfHelper._log.Trace(ex, nameof (CloseHost));
    }
  }

  private static void CloseChannel<TEndPointType>(ChannelFactory<TEndPointType> pipeFactory)
  {
    try
    {
      WcfHelper._log.Trace("WcfHelper: CloseChannel ");
      pipeFactory?.Close();
    }
    catch (Exception ex)
    {
      WcfHelper._log.Trace(ex, nameof (CloseChannel));
    }
  }

  public static void ProcessKill(Process process)
  {
    try
    {
      if (process == null || process.HasExited)
        return;
      WcfHelper._log.Trace($"WcfHelper: ProcessKill {process.ProcessName} {process.Id.ToString()}");
      ProcessValidator.KillProcessById(process.Id, 60000);
    }
    catch (Exception ex)
    {
      WcfHelper._log.Trace(ex, nameof (ProcessKill));
    }
  }
}
