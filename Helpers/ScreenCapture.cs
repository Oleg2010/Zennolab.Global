// Decompiled with JetBrains decompiler
// Type: Global.Helpers.ScreenCapture
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.Helpers;

public static class ScreenCapture
{
  public static Image CaptureScreen()
  {
    return ScreenCapture.CaptureWindow(ScreenCapture.User32.GetDesktopWindow());
  }

  public static Image CaptureWindow(IntPtr handle)
  {
    IntPtr windowDc = ScreenCapture.User32.GetWindowDC(handle);
    ScreenCapture.User32.RECT rect1 = new ScreenCapture.User32.RECT();
    ScreenCapture.User32.GetWindowRect(handle, ref rect1);
    int num1 = rect1.right - rect1.left;
    int num2 = rect1.bottom - rect1.top;
    ScreenCapture.User32.RECT rect2 = new ScreenCapture.User32.RECT();
    ScreenCapture.User32.GetClientRect(handle, ref rect2);
    int num3 = (num1 - (rect2.right - rect2.left)) / 2;
    IntPtr compatibleDc = ScreenCapture.GDI32.CreateCompatibleDC(windowDc);
    IntPtr compatibleBitmap = ScreenCapture.GDI32.CreateCompatibleBitmap(windowDc, rect2.right, rect2.bottom);
    IntPtr hObject = ScreenCapture.GDI32.SelectObject(compatibleDc, compatibleBitmap);
    ScreenCapture.GDI32.BitBlt(compatibleDc, -num3, -(num2 - num3 - (rect2.bottom - rect2.top)), num1 - num3, num2 - num3, windowDc, 0, 0, 13369376);
    ScreenCapture.GDI32.SelectObject(compatibleDc, hObject);
    ScreenCapture.GDI32.DeleteDC(compatibleDc);
    ScreenCapture.User32.ReleaseDC(handle, windowDc);
    Bitmap bitmap = Image.FromHbitmap(compatibleBitmap);
    ScreenCapture.GDI32.DeleteObject(compatibleBitmap);
    return (Image) bitmap;
  }

  public static void CaptureWindowToFile(IntPtr handle, string filename, ImageFormat format)
  {
    ScreenCapture.CaptureWindow(handle).Save(filename, format);
  }

  public static void CaptureScreenToFile(string filename, ImageFormat format)
  {
    ScreenCapture.CaptureScreen().Save(filename, format);
  }

  private class GDI32
  {
    public const int SRCCOPY = 13369376;

    [DllImport("gdi32.dll")]
    public static extern bool BitBlt(
      IntPtr hObject,
      int nXDest,
      int nYDest,
      int nWidth,
      int nHeight,
      IntPtr hObjectSource,
      int nXSrc,
      int nYSrc,
      int dwRop);

    [DllImport("gdi32.dll")]
    public static extern IntPtr CreateCompatibleBitmap(IntPtr hDC, int nWidth, int nHeight);

    [DllImport("gdi32.dll")]
    public static extern IntPtr CreateCompatibleDC(IntPtr hDC);

    [DllImport("gdi32.dll")]
    public static extern bool DeleteDC(IntPtr hDC);

    [DllImport("gdi32.dll")]
    public static extern bool DeleteObject(IntPtr hObject);

    [DllImport("gdi32.dll")]
    public static extern IntPtr SelectObject(IntPtr hDC, IntPtr hObject);
  }

  private class User32
  {
    [DllImport("user32.dll")]
    public static extern IntPtr GetDesktopWindow();

    [DllImport("user32.dll")]
    public static extern IntPtr GetWindowDC(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern IntPtr ReleaseDC(IntPtr hWnd, IntPtr hDC);

    [DllImport("user32.dll")]
    public static extern IntPtr GetWindowRect(IntPtr hWnd, ref ScreenCapture.User32.RECT rect);

    [DllImport("user32.dll")]
    public static extern IntPtr GetClientRect(IntPtr hWnd, ref ScreenCapture.User32.RECT rect);

    public struct RECT
    {
      public int left;
      public int top;
      public int right;
      public int bottom;
    }
  }
}
