// Decompiled with JetBrains decompiler
// Type: Global.WinApi.Gdi32
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.WinApi;

public class Gdi32
{
  private const string dllname = "gdi32.dll";

  [DllImport("gdi32.dll")]
  public static extern unsafe IntPtr CreateDIBSection(
    IntPtr dc,
    BITMAPINFO* p2,
    int p3,
    int* p4,
    int p5,
    int p6);

  [DllImport("gdi32.dll")]
  public static extern bool PatBlt(IntPtr dc, int x, int y, int width, int height, int rop);

  [DllImport("gdi32.dll")]
  public static extern int GetDeviceCaps(IntPtr dc, int index);

  [DllImport("gdi32.dll", SetLastError = true)]
  public static extern IntPtr CreateDC(
    string lpszDriver,
    string lpszDevice,
    string lpszOutput,
    IntPtr lpInitData);

  [DllImport("gdi32.dll", SetLastError = true)]
  public static extern bool DeleteDC(IntPtr hdc);

  [DllImport("gdi32.dll", SetLastError = true)]
  public static extern bool SetStretchBltMode(IntPtr hdc, StretchMode iStretchMode);

  [DllImport("gdi32.dll", SetLastError = true)]
  public static extern bool StretchBlt(
    IntPtr hdcDest,
    int nXDest,
    int nYDest,
    int nDestWidth,
    int nDestHeight,
    IntPtr hdcSrc,
    int nXSrc,
    int nYSrc,
    int nSrcWidth,
    int nSrcHeight,
    TernaryRasterOperations dwRop);

  [DllImport("gdi32.dll", SetLastError = true)]
  public static extern bool DeleteObject(IntPtr hObject);

  [DllImport("gdi32.dll", SetLastError = true)]
  public static extern int GetObject(IntPtr handle, int cbBuffer, IntPtr lpvObject);

  [DllImport("gdi32.dll", SetLastError = true)]
  public static extern int GetObject(IntPtr handle, int cbBuffer, ref BITMAP lpvObject);

  [DllImport("gdi32.dll", SetLastError = true)]
  public static extern int GetObject(IntPtr handle, int cbBuffer, ref DIBSECTION lpvObject);

  [DllImport("gdi32.dll", SetLastError = true)]
  public static extern int GetDIBits(
    [In] IntPtr hdc,
    [In] IntPtr hbmp,
    uint uStartScan,
    uint cScanLines,
    [Out] byte[] lpvBits,
    IntPtr lpbmi,
    uint uUsage);

  [DllImport("gdi32.dll", SetLastError = true)]
  public static extern int GetDIBits(
    [In] IntPtr hdc,
    [In] IntPtr hbmp,
    uint uStartScan,
    uint cScanLines,
    [Out] byte[] lpvBits,
    ref BITMAPINFO lpbmi,
    DIB_Color_Mode uUsage);

  [DllImport("gdi32.dll", SetLastError = true)]
  public static extern int GetDIBits(
    [In] IntPtr hdc,
    [In] IntPtr hbmp,
    uint uStartScan,
    uint cScanLines,
    [Out] byte[] lpvBits,
    ref BITMAPINFO_32BPP lpbmi,
    uint uUsage);

  [DllImport("gdi32.dll", SetLastError = true)]
  public static extern unsafe int GetDIBits(
    [In] IntPtr hdc,
    [In] IntPtr hbmp,
    uint uStartScan,
    uint cScanLines,
    void* lpvBits,
    ref BITMAPINFO lpbmi,
    uint uUsage);

  [DllImport("gdi32.dll", SetLastError = true)]
  public static extern unsafe int GetDIBits(
    [In] IntPtr hdc,
    [In] IntPtr hbmp,
    uint uStartScan,
    uint cScanLines,
    void* lpvBits,
    ref BITMAPINFO_32BPP lpbmi,
    uint uUsage);

  [DllImport("gdi32.dll", SetLastError = true)]
  public static extern IntPtr CreateCompatibleDC(IntPtr hdc);

  [DllImport("gdi32.dll", SetLastError = true)]
  public static extern IntPtr CreateCompatibleBitmap(IntPtr hdc, int cx, int cy);

  [DllImport("gdi32.dll", SetLastError = true)]
  public static extern IntPtr SelectObject(IntPtr hDc, IntPtr h);

  [DllImport("gdi32.dll", SetLastError = true)]
  public static extern IntPtr BitBlt(
    IntPtr hdc,
    int x,
    int y,
    int cx,
    int cy,
    IntPtr hdcSrc,
    int x1,
    int y1,
    uint dwRop);
}
