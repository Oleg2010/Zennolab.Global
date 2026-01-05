// Decompiled with JetBrains decompiler
// Type: Global.WinApi.GDIShell
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Drawing;

#nullable disable
namespace Global.WinApi;

public class GDIShell : IDisposable
{
  public IntPtr _handle;
  public IntPtr _dc;
  public PAINTSTRUCT _ps;
  public int _screenLogPixels;

  public RECT GetClientRect()
  {
    RECT lpRect = new RECT();
    User32.GetClientRect(this._handle, ref lpRect);
    return lpRect;
  }

  public bool Draw(Bitmap bmp, Rectangle dst)
  {
    return this.StretchBlt(bmp, dst, TernaryRasterOperations.SRCCOPY);
  }

  public bool Draw(Bitmap bmp, Rectangle dst, int TransparentColor)
  {
    return this.TransparentBlt(bmp, dst, TransparentColor);
  }

  public bool Draw(Bitmap bmp, int x, int y)
  {
    Rectangle dst = new Rectangle(x, y, bmp.Width, bmp.Height);
    return this.StretchBlt(bmp, dst, TernaryRasterOperations.SRCCOPY);
  }

  public bool TransparentBlt(Bitmap bmp, Rectangle dst, int TransparentColor)
  {
    IntPtr num1 = IntPtr.Zero;
    IntPtr num2 = IntPtr.Zero;
    try
    {
      Rectangle rectangle = new Rectangle(new Point(0, 0), bmp.Size);
      num1 = bmp.GetHbitmap();
      num2 = Gdi32.CreateCompatibleDC(this._dc);
      Gdi32.SelectObject(num2, num1);
      return Msimg32.TransparentBlt(this._dc, dst.Left, dst.Top, dst.Width, dst.Height, num2, rectangle.Left, rectangle.Top, rectangle.Width, rectangle.Height, TransparentColor);
    }
    finally
    {
      if (num2 != IntPtr.Zero)
        Gdi32.DeleteDC(num2);
      if (num1 != IntPtr.Zero)
        Gdi32.DeleteObject(num1);
    }
  }

  public bool StretchBlt(Bitmap bmp, Rectangle dst, TernaryRasterOperations Rop)
  {
    IntPtr num1 = IntPtr.Zero;
    IntPtr num2 = IntPtr.Zero;
    try
    {
      Rectangle rectangle = new Rectangle(new Point(0, 0), bmp.Size);
      num1 = bmp.GetHbitmap();
      num2 = Gdi32.CreateCompatibleDC(this._dc);
      Gdi32.SelectObject(num2, num1);
      return Gdi32.StretchBlt(this._dc, dst.Left, dst.Top, dst.Width, dst.Height, num2, rectangle.Left, rectangle.Top, rectangle.Width, rectangle.Height, Rop);
    }
    finally
    {
      if (num2 != IntPtr.Zero)
        Gdi32.DeleteDC(num2);
      if (num1 != IntPtr.Zero)
        Gdi32.DeleteObject(num1);
    }
  }

  public bool InvalidateRect(Rectangle rect, bool erase)
  {
    RECT rect1 = new RECT(rect.Left, rect.Top, rect.Right, rect.Bottom);
    return User32.InvalidateRect(this._handle, ref rect1, erase);
  }

  public Point GetCursorPos()
  {
    POINT lpPoint = new POINT();
    User32.GetCursorPos(out lpPoint);
    return (Point) lpPoint;
  }

  public unsafe void BeginPaint()
  {
    PAINTSTRUCT* lpPaint = stackalloc PAINTSTRUCT[1];
    this._dc = User32.BeginPaint(this._handle, lpPaint);
    this._ps = lpPaint[0];
  }

  public unsafe void EndPaint()
  {
    PAINTSTRUCT* lpPaint = stackalloc PAINTSTRUCT[1]
    {
      this._ps
    };
    User32.EndPaint(this._handle, lpPaint);
  }

  protected void InitScreenLogPixels()
  {
    IntPtr dc = User32.GetDC(IntPtr.Zero);
    this._screenLogPixels = Gdi32.GetDeviceCaps(dc, 90);
    User32.ReleaseDC(IntPtr.Zero, dc);
  }

  public GDIShell(IntPtr Handle)
  {
    this._handle = Handle;
    this._dc = User32.GetDC(Handle);
    this.InitScreenLogPixels();
  }

  public virtual void Dispose() => User32.ReleaseDC(this._handle, this._dc);
}
