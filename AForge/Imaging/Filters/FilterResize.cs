// Decompiled with JetBrains decompiler
// Type: Global.AForge.Imaging.Filters.FilterResize
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Drawing;
using System.Drawing.Imaging;

#nullable disable
namespace Global.AForge.Imaging.Filters;

public abstract class FilterResize : FilterAnyToAnyNew
{
  protected int _newWidth;
  protected int _newHeight;

  public int NewWidth
  {
    get => this._newWidth;
    set => this._newWidth = Math.Max(1, value);
  }

  public int NewHeight
  {
    get => this._newHeight;
    set => this._newHeight = Math.Max(1, value);
  }

  protected FilterResize(int newWidth, int newHeight)
  {
    this._newWidth = newWidth;
    this._newHeight = newHeight;
  }

  protected override Size CalculateNewImageSize(BitmapData sourceData)
  {
    return new Size(this._newWidth, this._newHeight);
  }
}
