// Decompiled with JetBrains decompiler
// Type: Global.Ribbon.CustomRibbonPageHeaderViewInfo
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraBars.Ribbon.ViewInfo;
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

#nullable disable
namespace Global.Ribbon;

internal class CustomRibbonPageHeaderViewInfo(RibbonViewInfo viewInfo) : RibbonPageHeaderViewInfo(viewInfo)
{
  [DllImport("dwmapi.dll", PreserveSig = false)]
  public static extern bool DwmIsCompositionEnabled();

  protected override bool IsGlassHeader
  {
    get
    {
      Version version = Environment.OSVersion.Version;
      if (version.Major < 6)
        return false;
      if (version >= new Version(6, 0) && version < new Version(6, 2))
        return CustomRibbonPageHeaderViewInfo.DwmIsCompositionEnabled();
      RibbonForm form = this.ViewInfo.Form;
      if (form == null)
        return false;
      return form.WindowState == FormWindowState.Normal || form.WindowState == FormWindowState.Maximized;
    }
  }
}
