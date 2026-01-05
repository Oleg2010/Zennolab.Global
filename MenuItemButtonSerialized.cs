// Decompiled with JetBrains decompiler
// Type: Global.MenuItemButtonSerialized
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global;

public class MenuItemButtonSerialized
{
  public string ResourceName { get; set; }

  public bool IsVisible { get; set; }

  public MenuItemButtonSerialized()
  {
  }

  public MenuItemButtonSerialized(string resourceName, bool isVisible)
  {
    this.ResourceName = resourceName;
    this.IsVisible = isVisible;
  }
}
