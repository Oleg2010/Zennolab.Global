// Decompiled with JetBrains decompiler
// Type: Global.Video.VideoConfig
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.Video;

public class VideoConfig
{
  private static readonly Lazy<VideoConfig> _instance = new Lazy<VideoConfig>((Func<VideoConfig>) (() => new VideoConfig()));

  protected VideoConfig()
  {
  }

  public static VideoConfig Instance => VideoConfig._instance.Value;

  public bool UseGpu
  {
    get
    {
      if (!GlobalSettings.Settings.ReadSetting<bool>("ProjectMaker", "ProjectPlayer", "UseGPUManual", (object) false) && GlobalSettings.Settings.ReadSetting<bool>("ProjectMaker", "ProjectPlayer", "UseGPU", (object) true))
        GlobalSettings.Settings.WriteSetting(("ProjectMaker", "ProjectPlayer", "UseGPU", (object) !VideoInfo.Instance.IsVirtual), ("ProjectMaker", "ProjectPlayer", "UseGPUManual", (object) true));
      return GlobalSettings.Settings.ReadSetting<bool>("ProjectMaker", "ProjectPlayer", "UseGPU", (object) true);
    }
    set
    {
      GlobalSettings.Settings.WriteSetting(("ProjectMaker", "ProjectPlayer", "UseGPU", (object) value), ("ProjectMaker", "ProjectPlayer", "UseGPUManual", (object) true));
    }
  }
}
