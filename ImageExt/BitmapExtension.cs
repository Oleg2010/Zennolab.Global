// Decompiled with JetBrains decompiler
// Type: Global.ImageExt.BitmapExtension
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.WinApi;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Security.Cryptography;

#nullable disable
namespace Global.ImageExt;

public static class BitmapExtension
{
  public static string GetMD5Hash(this Bitmap bitmap)
  {
    Stopwatch stopwatch = new Stopwatch();
    stopwatch.Start();
    try
    {
      using (MD5 md5 = MD5.Create())
      {
        using (MemoryStream inputStream = new MemoryStream())
        {
          bitmap.Save((Stream) inputStream, ImageFormat.Jpeg);
          inputStream.Position = 0L;
          inputStream.ToArray();
          return BitConverter.ToString(md5.ComputeHash((Stream) inputStream)).Replace("-", string.Empty);
        }
      }
    }
    finally
    {
      stopwatch.Stop();
      long elapsedMilliseconds = stopwatch.ElapsedMilliseconds;
    }
  }

  public static bool GetWindowZOrder(IntPtr hwnd, out int zOrder)
  {
    IntPtr window = User32.GetWindow(hwnd, 1U);
    int num = 0;
    IntPtr hWnd = window;
    while (hWnd != IntPtr.Zero)
    {
      if (hwnd == hWnd)
      {
        zOrder = num;
        return true;
      }
      hWnd = User32.GetWindow(hWnd, 3U);
      ++num;
    }
    zOrder = int.MinValue;
    return false;
  }

  public static int GetWindowZOrder(IntPtr hwnd)
  {
    int zOrder;
    return !BitmapExtension.GetWindowZOrder(hwnd, out zOrder) ? -1 : zOrder;
  }

  public static Image CaptureWindow(
    IntPtr handle,
    double screenScaleFactor = 1.0,
    int padX = 0,
    int padY = 0,
    int padR = 0,
    int padB = 0)
  {
    IntPtr num1 = IntPtr.Zero;
    IntPtr num2 = IntPtr.Zero;
    IntPtr num3 = IntPtr.Zero;
    try
    {
      num3 = User32.GetDC(handle);
      if (IntPtr.Zero.Equals((object) num3))
        return (Image) null;
      RECT lpRect = new RECT();
      User32.GetWindowRect(handle, ref lpRect);
      int num4 = (int) ((double) (lpRect.Right - lpRect.Left) * screenScaleFactor);
      int num5 = (int) ((double) (lpRect.Bottom - lpRect.Top) * screenScaleFactor);
      int cx = num4 - (padX + padR);
      int cy = num5 - (padY + padB);
      num1 = Gdi32.CreateCompatibleDC(num3);
      num2 = Gdi32.CreateCompatibleBitmap(num3, cx, cy);
      IntPtr h = Gdi32.SelectObject(num1, num2);
      Gdi32.BitBlt(num1, 0, 0, cx, cy, num3, padX, padY, 13369376U);
      Gdi32.SelectObject(num1, h);
      return (Image) Image.FromHbitmap(num2);
    }
    finally
    {
      if (num1 != IntPtr.Zero)
        Gdi32.DeleteDC(num1);
      if (handle != IntPtr.Zero && num3 != IntPtr.Zero)
        User32.ReleaseDC(handle, num3);
      if (num2 != IntPtr.Zero)
        Gdi32.DeleteObject(num2);
    }
  }
}
