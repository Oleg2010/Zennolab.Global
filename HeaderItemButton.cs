// Decompiled with JetBrains decompiler
// Type: Global.HeaderItemButton
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global;

public class HeaderItemButton : ICloneable
{
  public string ResourceName { get; set; }

  public bool IsVisible { get; set; }

  public string Caption { get; set; }

  public HeaderItemButton(string resourceName, bool isVisible, string caption)
  {
    this.ResourceName = resourceName;
    this.IsVisible = isVisible;
    this.Caption = caption;
  }

  public HeaderItemButton()
  {
  }

  public virtual object Clone()
  {
    return (object) new HeaderItemButton()
    {
      ResourceName = this.ResourceName,
      IsVisible = this.IsVisible,
      Caption = this.Caption
    };
  }

  public override string ToString() => $"{this.ResourceName} {this.Caption} {this.IsVisible}";
}
