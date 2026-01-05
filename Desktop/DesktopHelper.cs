// Decompiled with JetBrains decompiler
// Type: Global.Desktop.DesktopHelper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.WinApi;
using System;
using System.Drawing;

#nullable disable
namespace Global.Desktop;

public class DesktopHelper
{
  public static DesktopParameters GetDesktopParameters(IntPtr desktopHandle)
  {
    if (!User32.IsWindow(desktopHandle))
      return (DesktopParameters) null;
    using (Graphics graphics = Graphics.FromHwnd(desktopHandle))
    {
      IntPtr hdc = graphics.GetHdc();
      int deviceCaps1 = Gdi32.GetDeviceCaps(hdc, 8);
      int deviceCaps2 = Gdi32.GetDeviceCaps(hdc, 118);
      int deviceCaps3 = Gdi32.GetDeviceCaps(hdc, 10);
      int deviceCaps4 = Gdi32.GetDeviceCaps(hdc, 117);
      double num = Math.Round((double) deviceCaps4 / (double) deviceCaps3, 2);
      graphics.ReleaseHdc(hdc);
      return new DesktopParameters()
      {
        ScalingFactor = num,
        Logical = new Size(deviceCaps1, deviceCaps3),
        Physical = new Size(deviceCaps2, deviceCaps4)
      };
    }
  }
}
