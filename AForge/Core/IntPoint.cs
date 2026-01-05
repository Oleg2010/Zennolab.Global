// Decompiled with JetBrains decompiler
// Type: Global.AForge.Core.IntPoint
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Globalization;

#nullable disable
namespace Global.AForge.Core;

[Serializable]
public struct IntPoint(int x, int y)
{
  public int X = x;
  public int Y = y;

  public float DistanceTo(IntPoint anotherPoint)
  {
    int num1 = this.X - anotherPoint.X;
    int num2 = this.Y - anotherPoint.Y;
    return (float) Math.Sqrt((double) (num1 * num1 + num2 * num2));
  }

  public float SquaredDistanceTo(Point anotherPoint)
  {
    double num1 = (double) this.X - (double) anotherPoint.X;
    float num2 = (float) this.Y - anotherPoint.Y;
    return (float) (num1 * num1 + (double) num2 * (double) num2);
  }

  public static IntPoint operator +(IntPoint point1, IntPoint point2)
  {
    return new IntPoint(point1.X + point2.X, point1.Y + point2.Y);
  }

  public static IntPoint Add(IntPoint point1, IntPoint point2)
  {
    return new IntPoint(point1.X + point2.X, point1.Y + point2.Y);
  }

  public static IntPoint operator -(IntPoint point1, IntPoint point2)
  {
    return new IntPoint(point1.X - point2.X, point1.Y - point2.Y);
  }

  public static IntPoint Subtract(IntPoint point1, IntPoint point2)
  {
    return new IntPoint(point1.X - point2.X, point1.Y - point2.Y);
  }

  public static IntPoint operator +(IntPoint point, int valueToAdd)
  {
    return new IntPoint(point.X + valueToAdd, point.Y + valueToAdd);
  }

  public static IntPoint Add(IntPoint point, int valueToAdd)
  {
    return new IntPoint(point.X + valueToAdd, point.Y + valueToAdd);
  }

  public static IntPoint operator -(IntPoint point, int valueToSubtract)
  {
    return new IntPoint(point.X - valueToSubtract, point.Y - valueToSubtract);
  }

  public static IntPoint Subtract(IntPoint point, int valueToSubtract)
  {
    return new IntPoint(point.X - valueToSubtract, point.Y - valueToSubtract);
  }

  public static IntPoint operator *(IntPoint point, int factor)
  {
    return new IntPoint(point.X * factor, point.Y * factor);
  }

  public static IntPoint Multiply(IntPoint point, int factor)
  {
    return new IntPoint(point.X * factor, point.Y * factor);
  }

  public static IntPoint operator /(IntPoint point, int factor)
  {
    return new IntPoint(point.X / factor, point.Y / factor);
  }

  public static IntPoint Divide(IntPoint point, int factor)
  {
    return new IntPoint(point.X / factor, point.Y / factor);
  }

  public static bool operator ==(IntPoint point1, IntPoint point2)
  {
    return point1.X == point2.X && point1.Y == point2.Y;
  }

  public static bool operator !=(IntPoint point1, IntPoint point2)
  {
    return point1.X != point2.X || point1.Y != point2.Y;
  }

  public override bool Equals(object obj) => obj is IntPoint intPoint && this == intPoint;

  public override int GetHashCode() => this.X.GetHashCode() + this.Y.GetHashCode();

  public static implicit operator Point(IntPoint point)
  {
    return new Point((float) point.X, (float) point.Y);
  }

  public static implicit operator DoublePoint(IntPoint point)
  {
    return new DoublePoint((double) point.X, (double) point.Y);
  }

  public override string ToString()
  {
    return string.Format((IFormatProvider) CultureInfo.InvariantCulture, "{0}, {1}", (object) this.X, (object) this.Y);
  }

  public float EuclideanNorm() => (float) Math.Sqrt((double) (this.X * this.X + this.Y * this.Y));
}
