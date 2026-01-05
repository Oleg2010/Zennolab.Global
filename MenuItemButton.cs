// Decompiled with JetBrains decompiler
// Type: Global.MenuItemButton
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Drawing;

#nullable disable
namespace Global;

public class MenuItemButton : HeaderItemButton, ICloneable
{
  public string Tooltip { get; set; }

  public Image Image { get; set; }

  public MenuItemButton(
    string resourceName,
    bool isVisible,
    string caption,
    string tooltip,
    Image image)
  {
    this.ResourceName = resourceName;
    this.IsVisible = isVisible;
    this.Caption = caption;
    this.Tooltip = tooltip;
    this.Image = image;
  }

  public MenuItemButton(HeaderItemButton button)
  {
    this.ResourceName = button.ResourceName;
    this.IsVisible = button.IsVisible;
    this.Caption = button.Caption;
  }

  public MenuItemButton()
  {
  }

  public override object Clone()
  {
    MenuItemButton menuItemButton = new MenuItemButton();
    menuItemButton.Caption = this.Caption;
    menuItemButton.Tooltip = this.Tooltip;
    menuItemButton.ResourceName = this.ResourceName;
    menuItemButton.IsVisible = this.IsVisible;
    menuItemButton.Image = this.Image;
    return (object) menuItemButton;
  }

  public override string ToString() => $"{this.ResourceName} {this.Caption} {this.IsVisible}";
}
