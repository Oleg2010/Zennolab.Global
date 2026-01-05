// Decompiled with JetBrains decompiler
// Type: Global.WcfHelpers.WcfKeeper`1
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using NLog;
using System;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Channels;
using ZennoLab.InterfacesLibrary;

#nullable disable
namespace Global.WcfHelpers;

public class WcfKeeper<T> : ICloneable where T : class, IWcfService
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  private T _service;
  private ChannelFactory<T> _pipeFactory;
  private bool _cloneAction;

  public WcfKeeper(T service, ChannelFactory<T> pipeFactory)
  {
    this._service = service;
    this._pipeFactory = pipeFactory;
    this._cloneAction = false;
  }

  public T Service
  {
    get
    {
      lock (this)
      {
        if (this._cloneAction)
          return this._service;
        try
        {
          this._service.IsAlive();
        }
        catch (Exception ex)
        {
          WcfKeeper<T>._log.Trace("WcfKeeper: Reinit " + typeof (T)?.ToString());
          this.Reinit();
        }
        return this._service;
      }
    }
  }

  public void Restart()
  {
    lock (this)
    {
      WcfKeeper<T>._log.Trace("WcfKeeper: Restart pid " + this.StartInfo.Pid.ToString());
      Process process;
      try
      {
        process = Process.GetProcessById(this.StartInfo.Pid);
      }
      catch (Exception ex)
      {
        process = (Process) null;
      }
      WcfHelper.ProcessKill(process);
      this.Reinit();
    }
  }

  public void Close()
  {
    lock (this)
    {
      try
      {
        try
        {
          this._pipeFactory?.Close();
        }
        catch
        {
          this._pipeFactory?.Abort();
        }
        try
        {
          if (!(this._service is IChannel service))
            return;
          service.Close();
        }
        catch
        {
          if (!(this._service is IChannel service))
            return;
          service.Abort();
        }
      }
      catch (Exception ex)
      {
        throw new Exception($"Could not close service with type {typeof (T)}", ex);
      }
      finally
      {
        this._service = default (T);
        this._pipeFactory = (ChannelFactory<T>) null;
      }
    }
  }

  public ChannelInfo Info { get; set; }

  public ProcessInfo StartInfo { get; set; }

  public WcfKeeper<T>.ActionAfterConnect AfterConnect { get; set; }

  public WcfKeeper<T>.ActionBeforeConnect BeforeConnect { get; set; }

  public bool CheckAlive
  {
    get => !this._cloneAction;
    set => this._cloneAction = !value;
  }

  public object Clone()
  {
    lock (this)
    {
      try
      {
        this._cloneAction = true;
        return (object) new WcfKeeper<T>(this._service, this._pipeFactory)
        {
          AfterConnect = this.AfterConnect,
          BeforeConnect = this.BeforeConnect,
          Info = this.Info,
          StartInfo = this.StartInfo
        };
      }
      finally
      {
        this._cloneAction = false;
      }
    }
  }

  private void Reinit()
  {
    try
    {
      WcfKeeper<T>._log.Trace("WcfKeeper: Reinit start ");
      if (this.BeforeConnect != null)
      {
        WcfKeeper<T>._log.Trace("WcfKeeper: Reinit BeforeConnect ");
        this.BeforeConnect(this);
      }
      NetNamedPipeBinding binding;
      if (this.StartInfo != null)
      {
        if (this.StartInfo != null && !this.StartInfo.RestartProcess)
        {
          WcfKeeper<T>._log.Trace("WcfKeeper: Skip reinit start ");
          WcfKeeper<T> keeper;
          ChannelFactory<T> pipeFactory;
          if (!WcfHelper.CreateChannel<T>(out keeper, out binding, out pipeFactory, this.Info))
            return;
          try
          {
            this._cloneAction = true;
            this._service = keeper.Service;
            this._pipeFactory = pipeFactory;
            return;
          }
          finally
          {
            this._cloneAction = false;
          }
        }
        else
        {
          Process process;
          if (this.StartInfo.SearchByName)
          {
            try
            {
              process = Process.GetProcessesByName(this.StartInfo.Name)[0];
              WcfKeeper<T>._log.Trace("WcfKeeper: Reinit found process by name " + this.StartInfo.Name);
            }
            catch (Exception ex)
            {
              process = (Process) null;
              WcfKeeper<T>._log.Trace("WcfKeeper: Reinit couldnt find process by name " + this.StartInfo.Name);
            }
          }
          else
          {
            try
            {
              process = Process.GetProcessById(this.StartInfo.Pid);
              WcfKeeper<T>._log.Trace("WcfKeeper: Reinit found process by id " + this.StartInfo.Pid.ToString());
            }
            catch (Exception ex)
            {
              process = (Process) null;
              WcfKeeper<T>._log.Trace("WcfKeeper: Reinit couldnt find process by id " + this.StartInfo.Pid.ToString());
            }
          }
          if (process == null || process.HasExited)
          {
            int pid = this.StartInfo.Pid;
            WcfKeeper<T> keeper;
            ChannelFactory<T> pipeFactory;
            if (!WcfHelper.RunAndConnectService<T>(out process, this.StartInfo, out keeper, out binding, out pipeFactory, this.Info))
              throw new Exception($"Could not restart service 1 with type {typeof (T)}");
            try
            {
              this._cloneAction = true;
              this._service = keeper.Service;
              this._pipeFactory = pipeFactory;
            }
            finally
            {
              this._cloneAction = false;
              this.StartInfo.Pid = keeper.StartInfo.Pid;
            }
            WcfKeeper<T>._log.Trace<int, int, System.Type>("Process {0} restart to {1}, service type is {2}", pid, this.StartInfo.Pid, typeof (T));
          }
          else
          {
            WcfKeeper<T> keeper;
            ChannelFactory<T> pipeFactory;
            if (WcfHelper.CreateChannel<T>(out keeper, out binding, out pipeFactory, this.Info))
            {
              try
              {
                this._cloneAction = true;
                this._service = keeper.Service;
                this._pipeFactory = pipeFactory;
              }
              finally
              {
                this._cloneAction = false;
              }
            }
            else
            {
              WcfHelper.ProcessKill(process);
              throw new Exception($"Could not restart service 2 with type {typeof (T)}");
            }
          }
        }
      }
      else
      {
        WcfKeeper<T> keeper;
        ChannelFactory<T> pipeFactory;
        if (!WcfHelper.CreateChannel<T>(out keeper, out binding, out pipeFactory, this.Info))
          throw new Exception($"Could not restart service 3 with type {typeof (T)}");
        try
        {
          this._cloneAction = true;
          this._service = keeper.Service;
          this._pipeFactory = pipeFactory;
        }
        finally
        {
          this._cloneAction = false;
        }
      }
      if (this.AfterConnect == null)
        return;
      WcfKeeper<T>._log.Trace("WcfKeeper: Reinit AfterConnect ");
      this.AfterConnect(this);
    }
    catch (Exception ex)
    {
      WcfKeeper<T>._log.Debug(ex, "Error in WcfKeeper<{0}>.Reinit()", new object[1]
      {
        (object) typeof (T)
      });
    }
  }

  public delegate void ActionAfterConnect(WcfKeeper<T> service) where T : class, IWcfService;

  public delegate void ActionBeforeConnect(WcfKeeper<T> service) where T : class, IWcfService;
}
