// Decompiled with JetBrains decompiler
// Type: Global.SpecialClass.Complex
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;

#nullable disable
namespace Global.SpecialClass;

public struct Complex
{
  private double _real;
  private double _imag;
  private static System.Random _rnd = new System.Random();

  public Complex(double real, double imag)
  {
    this._real = real;
    this._imag = imag;
  }

  public Complex(Complex z)
  {
    this._real = z.real;
    this._imag = z.imag;
  }

  public void complex(double re, double im)
  {
    this._real = re;
    this._imag = im;
  }

  public static Complex Random()
  {
    return new Complex()
    {
      real = Complex._rnd.NextDouble(),
      imag = Complex._rnd.NextDouble()
    };
  }

  public static Complex Random(double lo, double hi)
  {
    Complex complex = new Complex();
    double num = hi - lo;
    complex.real = lo + num * Complex._rnd.NextDouble();
    complex.imag = lo + num * Complex._rnd.NextDouble();
    return complex;
  }

  public double real
  {
    get => this._real;
    set => this._real = value;
  }

  public double imag
  {
    get => this._imag;
    set => this._imag = value;
  }

  public static Complex operator +(Complex z1, Complex z2)
  {
    return new Complex(z1.real + z2.real, z1.imag + z2.imag);
  }

  public static Complex operator -(Complex z1, Complex z2)
  {
    return new Complex(z1.real - z2.real, z1.imag - z2.imag);
  }

  public static Complex operator -(Complex z)
  {
    z.real = -z.real;
    z.imag = -z.imag;
    return z;
  }

  public static Complex operator *(Complex z1, Complex z2)
  {
    return new Complex(z1.real * z2.real - z1.imag * z2.imag, z1.real * z2.imag + z1.imag * z2.real);
  }

  public static Complex operator *(Complex z, double dval)
  {
    return new Complex()
    {
      real = z.real * dval,
      imag = z.imag * dval
    };
  }

  public static Complex operator *(double dval, Complex z)
  {
    return new Complex()
    {
      real = z.real * dval,
      imag = z.imag * dval
    };
  }

  public static Complex operator /(Complex z1, Complex z2)
  {
    double num = z2.real * z2.real + z2.imag * z2.imag;
    return new Complex((z1.real * z2.real + z1.imag * z2.imag) / num, (z1.imag * z2.real - z1.real * z2.imag) / num);
  }

  public static Complex operator /(Complex z, double dval)
  {
    return new Complex()
    {
      real = z.real / dval,
      imag = z.imag / dval
    };
  }

  public static bool operator ==(Complex z1, Complex z2)
  {
    return z1.real == z2.real && z1.imag == z2.imag;
  }

  public static bool operator !=(Complex z1, Complex z2)
  {
    return z1.real != z2.real || z1.imag != z2.imag;
  }

  public Complex Conjugate => new Complex(this._real, -this._imag);

  public double Norm => Math.Sqrt(this._real * this._real + this._imag * this._imag);

  public double AbsoluteSquare => (this * this.Conjugate).real;

  public double Modulus => Math.Sqrt(this._real * this._real + this._imag * this._imag);

  public double Argument => Math.Atan2(this._imag, this._real);

  public static Complex Polar(double modulus, double argument)
  {
    return new Complex(modulus * Math.Cos(argument), modulus * Math.Sin(argument));
  }

  public static Complex Pow(Complex baseNumber, Complex index)
  {
    return Complex.Exp(index * Complex.Log(baseNumber));
  }

  public static Complex Pow(Complex baseNumber, long index)
  {
    return Complex.Exp(new Complex((double) index, 0.0) * Complex.Log(baseNumber));
  }

  public static Complex Sqrt(Complex z)
  {
    double num = Math.Sqrt(z.real * z.real + z.imag * z.imag) + z.real;
    return new Complex(Math.Sqrt(0.5 * num), Math.Sqrt(0.5 / num) * z.imag);
  }

  public static Complex Recip(Complex z)
  {
    if (z.real == 0.0 && z.imag == 0.0)
    {
      Console.WriteLine("multiplicative inverse (reciprocal) not defined for complex zero");
      return z;
    }
    return new Complex(1.0, 0.0)
    {
      real = z.real / (z.real * z.real + z.imag * z.imag),
      imag = -z.imag / (z.real * z.real + z.imag * z.imag)
    };
  }

  public Complex SetPolar(double mod, double arg)
  {
    Complex complex = new Complex();
    double num = arg;
    complex.real = mod * Math.Cos(num);
    complex.imag = mod * Math.Sin(num);
    return complex;
  }

  public static Complex NthRoot(Complex z, long n, long k)
  {
    double modulus = z.Modulus;
    double num1 = z.Argument;
    double num2 = Math.Exp(Math.Log(modulus) / (double) n);
    Complex complex = new Complex();
    double num3 = num1 / (double) n + (double) (2L * k) * Math.PI / (double) n;
    complex.real = num2 * Math.Cos(num3);
    complex.imag = num2 * Math.Sin(num3);
    return complex;
  }

  public static Complex Cos(Complex z)
  {
    Complex complex1 = Complex.Exp(new Complex(-z.imag, z.real));
    Complex complex2 = Complex.Exp(new Complex(z.imag, -z.real));
    return new Complex(0.5 * (complex1.real + complex2.real), 0.5 * (complex1.imag + complex2.imag));
  }

  public static Complex Cosh(Complex z)
  {
    Complex complex1 = Complex.Exp(z);
    Complex complex2 = Complex.Exp(new Complex(-z.real, -z.imag));
    return new Complex(0.5 * (complex1.real + complex2.real), 0.5 * (complex1.imag + complex2.imag));
  }

  public static Complex Sin(Complex z)
  {
    Complex complex1 = Complex.Exp(new Complex(-z.imag, z.real));
    Complex complex2 = Complex.Exp(new Complex(z.imag, -z.real));
    return new Complex(0.5 * (complex1.imag - complex2.imag), 0.5 * (complex2.real - complex1.real));
  }

  public static Complex Sinh(Complex z)
  {
    Complex complex1 = Complex.Exp(z);
    Complex complex2 = Complex.Exp(new Complex(-z.real, -z.imag));
    return new Complex(0.5 * (complex1.real - complex2.real), 0.5 * (complex1.imag - complex2.imag));
  }

  public static Complex Tan(Complex z) => Complex.Sin(z) / Complex.Cos(z);

  public static Complex Tanh(Complex z) => Complex.Sinh(z) / Complex.Cosh(z);

  public static Complex Exp(Complex z)
  {
    double num = Math.Exp(z.real);
    return new Complex(num * Math.Cos(z.imag), num * Math.Sin(z.imag));
  }

  public static Complex Log(Complex z) => new Complex(Math.Log(z.Modulus), z.Argument);

  public static Complex Log10(Complex z)
  {
    Complex complex = Complex.Log(z);
    complex.real /= 2.3025850929940459;
    complex.imag /= 2.3025850929940459;
    return complex;
  }

  public override string ToString() => $"( {this.real},  {this.imag} )";

  public override bool Equals(object obj) => base.Equals(obj);

  public override int GetHashCode() => this._real.GetHashCode() ^ this._imag.GetHashCode();

  public void Show() => Console.WriteLine(this.ToString());

  public void ShowPolar() => Console.WriteLine($"{this.Modulus} * e^(i * {this.Argument})");

  public string Polar()
  {
    Complex complex = new Complex(this);
    double modulus = complex.Modulus;
    string str1 = modulus.ToString();
    modulus = complex.Argument;
    string str2 = modulus.ToString();
    return $"{str1} * e^(i * {str2})";
  }

  public void Dump()
  {
  }

  public void DumpPolar()
  {
  }

  private double Truncate(double dval, int ndigs)
  {
    double num = Math.Pow(10.0, (double) ndigs);
    dval *= num;
    dval = Math.Round(dval);
    dval /= num;
    return dval;
  }

  public Complex Round(int ndigs)
  {
    Complex complex = new Complex(this);
    complex.real = this.Truncate(complex.real, ndigs);
    complex.imag = this.Truncate(complex.imag, ndigs);
    return complex;
  }
}
