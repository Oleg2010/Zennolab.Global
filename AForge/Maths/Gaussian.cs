// Decompiled with JetBrains decompiler
// Type: Global.AForge.Maths.Gaussian
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.AForge.Maths;

public class Gaussian
{
  private double _sigma = 1.0;
  private double _sqrSigma = 1.0;

  public double Sigma
  {
    get => this._sigma;
    set
    {
      this._sigma = Math.Max(1E-08, value);
      this._sqrSigma = this._sigma * this._sigma;
    }
  }

  public Gaussian()
  {
  }

  public Gaussian(double sigma) => this.Sigma = sigma;

  public double Function(double x)
  {
    return Math.Exp(x * x / (-2.0 * this._sqrSigma)) / (Math.Sqrt(2.0 * Math.PI) * this._sigma);
  }

  public double Function2D(double x, double y)
  {
    return Math.Exp((x * x + y * y) / (-2.0 * this._sqrSigma)) / (2.0 * Math.PI * this._sqrSigma);
  }

  public double[] Kernel(int size)
  {
    if (size % 2 == 0 || size < 3 || size > 101)
      throw new ArgumentException();
    int num = size / 2;
    double[] numArray = new double[size];
    int x = -num;
    for (int index = 0; index < size; ++index)
    {
      numArray[index] = this.Function((double) x);
      ++x;
    }
    return numArray;
  }

  public double[,] Kernel2D(int size)
  {
    if (size % 2 == 0 || size < 3 || size > 101)
      throw new ArgumentException();
    int num = size / 2;
    double[,] numArray = new double[size, size];
    int y = -num;
    for (int index1 = 0; index1 < size; ++index1)
    {
      int x = -num;
      for (int index2 = 0; index2 < size; ++index2)
      {
        numArray[index1, index2] = this.Function2D((double) x, (double) y);
        ++x;
      }
      ++y;
    }
    return numArray;
  }

  public int[] KernelDiscret(int size)
  {
    double[] numArray1 = this.Kernel(size);
    double num1 = numArray1[0];
    double num2 = num1;
    double num3 = double.MaxValue;
    for (int index1 = 1; index1 <= 5; ++index1)
    {
      double num4 = 0.0;
      double num5 = (double) index1 / num1;
      for (int index2 = 0; index2 < size; ++index2)
      {
        double num6;
        double num7 = (num6 = numArray1[index2] * num5) - num6;
        num4 += num7 * num7;
      }
      if (num4 < num3)
      {
        num3 = num4;
        num2 = num5;
      }
    }
    int[] numArray2 = new int[size];
    for (int index = 0; index < size; ++index)
      numArray2[index] = (int) (numArray1[index] * num2);
    return numArray2;
  }

  public int[,] KernelDiscret2D(int size)
  {
    double[,] numArray1 = this.Kernel2D(size);
    double num1 = numArray1[0, 0];
    double num2 = numArray1[size >> 1, size >> 1];
    double num3 = num1;
    double num4 = double.MaxValue;
    for (int index1 = 1; index1 <= 5; ++index1)
    {
      double num5 = 0.0;
      double num6 = (double) index1 / num1;
      if (num2 * num6 > (double) ushort.MaxValue)
        num6 = (double) ushort.MaxValue / num2;
      for (int index2 = 0; index2 < size; ++index2)
      {
        for (int index3 = 0; index3 < size; ++index3)
        {
          double num7;
          double num8 = (num7 = numArray1[index2, index3] * num6) - num7;
          num5 += num8 * num8;
        }
      }
      if (num5 < num4)
      {
        num4 = num5;
        num3 = num6;
      }
    }
    int[,] numArray2 = new int[size, size];
    for (int index4 = 0; index4 < size; ++index4)
    {
      for (int index5 = 0; index5 < size; ++index5)
        numArray2[index4, index5] = (int) (numArray1[index4, index5] * num3);
    }
    return numArray2;
  }
}
