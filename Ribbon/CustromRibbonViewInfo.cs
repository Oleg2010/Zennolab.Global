// Decompiled with JetBrains decompiler
// Type: Global.Ribbon.CustromRibbonViewInfo
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraBars.Ribbon.ViewInfo;

#nullable disable
namespace Global.Ribbon;

internal class CustromRibbonViewInfo(RibbonControl ribbon) : RibbonViewInfo(ribbon)
{
  protected override RibbonPageHeaderViewInfo CreateHeaderInfo()
  {
    return (RibbonPageHeaderViewInfo) new CustomRibbonPageHeaderViewInfo((RibbonViewInfo) this);
  }
}
