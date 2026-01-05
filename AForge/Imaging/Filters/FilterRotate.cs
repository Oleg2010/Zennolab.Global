// Decompiled with JetBrains decompiler
// Type: Global.AForge.Imaging.Filters.FilterRotate
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Drawing;
using System.Drawing.Imaging;

#nullable disable
namespace Global.AForge.Imaging.Filters;

public abstract class FilterRotate : FilterAnyToAnyNew
{
  protected double _angle;
  protected bool _keepSize;
  protected Color _fillColor = Color.FromArgb(0, 0, 0);

  public double Angle
  {
    get => this._angle;
    set => this._angle = value % 360.0;
  }

  public bool KeepSize
  {
    get => this._keepSize;
    set => this._keepSize = value;
  }

  public Color FillColor
  {
    get => this._fillColor;
    set => this._fillColor = value;
  }

  public FilterRotate(double angle) => this._angle = angle;

  public FilterRotate(double angle, bool keepSize)
  {
    this._angle = angle;
    this._keepSize = keepSize;
  }

  protected override Size CalculateNewImageSize(BitmapData sourceData)
  {
    if (this._keepSize)
      return new Size(sourceData.Width, sourceData.Height);
    double num1 = -this._angle * Math.PI / 180.0;
    double num2 = Math.Cos(num1);
    double num3 = Math.Sin(num1);
    double num4 = (double) sourceData.Width / 2.0;
    double num5 = (double) sourceData.Height / 2.0;
    double val1_1 = num4 * num2;
    double val1_2 = num4 * num3;
    double val2_1 = num4 * num2 - num5 * num3;
    double val2_2 = num4 * num3 + num5 * num2;
    double val1_3 = -num5 * num3;
    double val1_4 = num5 * num2;
    double val2_3 = 0.0;
    double val2_4 = 0.0;
    return new Size((int) ((Math.Max(Math.Max(val1_1, val2_1), Math.Max(val1_3, val2_3)) - Math.Min(Math.Min(val1_1, val2_1), Math.Min(val1_3, val2_3))) * 2.0 + 0.5), (int) ((Math.Max(Math.Max(val1_2, val2_2), Math.Max(val1_4, val2_4)) - Math.Min(Math.Min(val1_2, val2_2), Math.Min(val1_4, val2_4))) * 2.0 + 0.5));
  }
}
