// Decompiled with JetBrains decompiler
// Type: Global.Video.VideoInfo
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;

#nullable disable
namespace Global.Video;

public class VideoInfo
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  private static readonly Lazy<VideoInfo> _instance = new Lazy<VideoInfo>((Func<VideoInfo>) (() => new VideoInfo()));
  private string[] _virtualList = new string[5]
  {
    "rdpuud",
    "hyper-v",
    "basic display",
    "virtualbox",
    "vmware"
  };
  private bool _dataLoaded;
  private string _name;
  private string _deviceId;

  protected VideoInfo()
  {
  }

  public static VideoInfo Instance => VideoInfo._instance.Value;

  private void GetData()
  {
    try
    {
      using (ManagementObjectSearcher managementObjectSearcher = new ManagementObjectSearcher("select Caption, PNPDeviceID from Win32_VideoController"))
      {
        using (ManagementObjectCollection.ManagementObjectEnumerator enumerator = managementObjectSearcher.Get().GetEnumerator())
        {
          if (!enumerator.MoveNext())
            return;
          ManagementBaseObject current = enumerator.Current;
          this._name = current.Properties["Caption"].Value as string;
          this._deviceId = current.Properties["PNPDeviceID"].Value as string;
          this._dataLoaded = true;
        }
      }
    }
    catch (Exception ex)
    {
      VideoInfo._log.Debug(ex, "GetFromWmi Error");
    }
  }

  public string AdapterName
  {
    get
    {
      if (!this._dataLoaded)
        this.GetData();
      return this._name;
    }
  }

  public string DeviceId
  {
    get
    {
      if (!this._dataLoaded)
        this.GetData();
      return this._deviceId;
    }
  }

  public bool IsVirtual
  {
    get
    {
      if (string.IsNullOrEmpty(this.DeviceId) && this._dataLoaded)
        return true;
      string name = this.AdapterName;
      if (name == null)
        return false;
      name = name.ToLower();
      return ((IEnumerable<string>) this._virtualList).Any<string>((Func<string, bool>) (a => name.Contains(a)));
    }
  }
}
