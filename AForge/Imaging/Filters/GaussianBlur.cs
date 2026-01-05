// Decompiled with JetBrains decompiler
// Type: Global.AForge.Imaging.Filters.GaussianBlur
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.AForge.Maths;
using System;
using System.Drawing;
using System.Drawing.Imaging;

#nullable disable
namespace Global.AForge.Imaging.Filters;

public sealed class GaussianBlur : IFilter, IInPlaceFilter, IInPlacePartialFilter
{
  private Convolution _filter;
  private double _sigma = 1.4;
  private int _size = 5;

  public double Sigma
  {
    get => this._sigma;
    set
    {
      this._sigma = Math.Max(0.5, Math.Min(5.0, value));
      this.CreateFilter();
    }
  }

  public int Size
  {
    get => this._size;
    set
    {
      this._size = Math.Max(3, Math.Min(21, value | 1));
      this.CreateFilter();
    }
  }

  public GaussianBlur() => this.CreateFilter();

  public GaussianBlur(double sigma) => this.Sigma = sigma;

  public GaussianBlur(double sigma, int size)
  {
    this.Sigma = sigma;
    this.Size = size;
  }

  public Bitmap Apply(Bitmap image) => this._filter.Apply(image);

  public Bitmap Apply(BitmapData imageData) => this._filter.Apply(imageData);

  public void ApplyInPlace(Bitmap image) => this._filter.ApplyInPlace(image);

  public void ApplyInPlace(BitmapData imageData) => this._filter.ApplyInPlace(imageData);

  public void ApplyInPlace(Bitmap image, Rectangle rect) => this._filter.ApplyInPlace(image, rect);

  public void ApplyInPlace(BitmapData imageData, Rectangle rect)
  {
    this._filter.ApplyInPlace(imageData, rect);
  }

  private void CreateFilter()
  {
    this._filter = new Convolution(new Gaussian(this._sigma).KernelDiscret2D(this._size));
  }
}
