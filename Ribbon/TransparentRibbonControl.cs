// Decompiled with JetBrains decompiler
// Type: Global.Ribbon.TransparentRibbonControl
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraBars.Ribbon.ViewInfo;

#nullable disable
namespace Global.Ribbon;

public class TransparentRibbonControl : RibbonControl
{
  protected override RibbonViewInfo CreateViewInfo()
  {
    return (RibbonViewInfo) new CustromRibbonViewInfo((RibbonControl) this);
  }
}
