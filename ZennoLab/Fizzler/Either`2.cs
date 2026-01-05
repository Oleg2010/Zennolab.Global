// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.Fizzler.Either`2
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Global.Zennolab.Fizzler;

internal abstract class Either<TA, TB> : IEquatable<Either<TA, TB>>
{
  private Either()
  {
  }

  public static Either<TA, TB> A(TA value) => (Either<TA, TB>) new Either<TA, TB>.AImpl(value);

  public static Either<TA, TB> B(TB value) => (Either<TA, TB>) new Either<TA, TB>.BImpl(value);

  public abstract override bool Equals(object obj);

  public abstract bool Equals(Either<TA, TB> obj);

  public abstract override int GetHashCode();

  public abstract override string ToString();

  public abstract TResult Fold<TResult>(Func<TA, TResult> a, Func<TB, TResult> b);

  public abstract TResult Fold<T, TResult>(T arg, Func<T, TA, TResult> a, Func<T, TB, TResult> b);

  private sealed class AImpl : Either<TA, TB>
  {
    private readonly TA _value;

    public AImpl(TA value) => this._value = value;

    public override int GetHashCode() => EqualityComparer<TA>.Default.GetHashCode(this._value);

    public override bool Equals(object obj)
    {
      return this.Equals((Either<TA, TB>) (obj as Either<TA, TB>.AImpl));
    }

    public override bool Equals(Either<TA, TB> obj)
    {
      return obj is Either<TA, TB>.AImpl aimpl && EqualityComparer<TA>.Default.Equals(this._value, aimpl._value);
    }

    public override TResult Fold<TResult>(Func<TA, TResult> a, Func<TB, TResult> b)
    {
      if (a == null)
        throw new ArgumentNullException(nameof (a));
      if (b == null)
        throw new ArgumentNullException(nameof (b));
      return a(this._value);
    }

    public override TResult Fold<T, TResult>(T arg, Func<T, TA, TResult> a, Func<T, TB, TResult> b)
    {
      if (a == null)
        throw new ArgumentNullException(nameof (a));
      if (b == null)
        throw new ArgumentNullException(nameof (b));
      return a(arg, this._value);
    }

    public override string ToString()
    {
      TA a = this._value;
      ref TA local = ref a;
      return ((object) local != null ? local.ToString() : (string) null) ?? string.Empty;
    }
  }

  private sealed class BImpl : Either<TA, TB>
  {
    private readonly TB _value;

    public BImpl(TB value) => this._value = value;

    public override int GetHashCode() => EqualityComparer<TB>.Default.GetHashCode(this._value);

    public override bool Equals(object obj)
    {
      return this.Equals((Either<TA, TB>) (obj as Either<TA, TB>.BImpl));
    }

    public override bool Equals(Either<TA, TB> obj)
    {
      return obj is Either<TA, TB>.BImpl bimpl && EqualityComparer<TB>.Default.Equals(this._value, bimpl._value);
    }

    public override TResult Fold<TResult>(Func<TA, TResult> a, Func<TB, TResult> b)
    {
      if (a == null)
        throw new ArgumentNullException(nameof (a));
      if (b == null)
        throw new ArgumentNullException(nameof (b));
      return b(this._value);
    }

    public override TResult Fold<T, TResult>(T arg, Func<T, TA, TResult> a, Func<T, TB, TResult> b)
    {
      if (a == null)
        throw new ArgumentNullException(nameof (a));
      if (b == null)
        throw new ArgumentNullException(nameof (b));
      return b(arg, this._value);
    }

    public override string ToString()
    {
      TB b = this._value;
      ref TB local = ref b;
      return ((object) local != null ? local.ToString() : (string) null) ?? string.Empty;
    }
  }
}
