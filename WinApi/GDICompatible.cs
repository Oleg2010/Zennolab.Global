// Decompiled with JetBrains decompiler
// Type: Global.WinApi.GDICompatible
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;

#nullable disable
namespace Global.WinApi;

public class GDICompatible : GDIShell
{
  public IntPtr _cmDC;
  private IntPtr _bmpMem;

  public void BeforePaint()
  {
    RECT clientRect = this.GetClientRect();
    Gdi32.PatBlt(this._dc, 0, 0, clientRect.Width, clientRect.Height, 15728673);
  }

  public void AfterPaint()
  {
    RECT clientRect = this.GetClientRect();
    Gdi32.BitBlt(this._cmDC, 0, 0, clientRect.Width, clientRect.Height, this._dc, 0, 0, 13369376U);
  }

  public unsafe void InitContext()
  {
    this._dc = Gdi32.CreateCompatibleDC(this._cmDC);
    BITMAPINFO* p2 = stackalloc BITMAPINFO[1];
    Rectangle clientRect = (Rectangle) this.GetClientRect();
    p2->bmiHeader.biSize = (uint) Marshal.SizeOf<BITMAPINFOHEADER>(p2->bmiHeader);
    p2->bmiHeader.biWidth = clientRect.Width;
    p2->bmiHeader.biHeight = clientRect.Height;
    p2->bmiHeader.biPlanes = (ushort) 1;
    p2->bmiHeader.biBitCount = (ushort) 24;
    p2->bmiHeader.biCompression = BitmapCompressionMode.BI_RGB;
    p2->bmiHeader.biSizeImage = 0U;
    p2->bmiHeader.biXPelsPerMeter = 0;
    p2->bmiHeader.biYPelsPerMeter = 0;
    p2->bmiHeader.biClrUsed = 0U;
    p2->bmiHeader.biClrImportant = 0U;
    p2->bmiColor1.rgbBlue = (byte) 0;
    p2->bmiColor1.rgbGreen = (byte) 0;
    p2->bmiColor1.rgbRed = (byte) 0;
    p2->bmiColor1.rgbReserved = (byte) 0;
    if ((p2->bmiHeader.biWidth | p2->bmiHeader.biHeight) != 0)
    {
      IntPtr dc = Gdi32.CreateDC(new StringBuilder("DISPLAY").ToString(), (string) null, (string) null, IntPtr.Zero);
      int* p4 = stackalloc int[1];
      this._bmpMem = Gdi32.CreateDIBSection(dc, p2, 0, p4, 0, 0);
      Gdi32.DeleteDC(dc);
    }
    Gdi32.SelectObject(this._dc, this._bmpMem);
  }

  public void FreeContext()
  {
    if (IntPtr.Zero.Equals((object) this._bmpMem))
      return;
    Gdi32.DeleteObject(this._bmpMem);
    Gdi32.DeleteDC(this._dc);
  }

  public void UpdateContext()
  {
    this.FreeContext();
    this.InitContext();
  }

  public void InvalidateRect() => User32.PostMessage(this._handle, WindowMessages.WM_PAINT, 0, 0);

  public IntPtr SendMessage(WindowMessages msg, int wparam, int lparam)
  {
    return User32.SendMessage(this._handle, msg, wparam, lparam);
  }

  public GDICompatible(IntPtr Handle)
    : base(Handle)
  {
    this._cmDC = this._dc;
  }

  public override void Dispose()
  {
    this.FreeContext();
    base.Dispose();
  }
}
