// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Utilities.BidirectionalDictionary`2
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Globalization;

#nullable disable
namespace Global.ZennoLab.Json.Utilities;

internal class BidirectionalDictionary<TFirst, TSecond>
{
  private readonly IDictionary<TFirst, TSecond> _firstToSecond;
  private readonly IDictionary<TSecond, TFirst> _secondToFirst;
  private readonly string _duplicateFirstErrorMessage;
  private readonly string _duplicateSecondErrorMessage;

  public BidirectionalDictionary()
    : this((IEqualityComparer<TFirst>) EqualityComparer<TFirst>.Default, (IEqualityComparer<TSecond>) EqualityComparer<TSecond>.Default)
  {
  }

  public BidirectionalDictionary(
    IEqualityComparer<TFirst> firstEqualityComparer,
    IEqualityComparer<TSecond> secondEqualityComparer)
    : this(firstEqualityComparer, secondEqualityComparer, "Duplicate item already exists for '{0}'.", "Duplicate item already exists for '{0}'.")
  {
  }

  public BidirectionalDictionary(
    IEqualityComparer<TFirst> firstEqualityComparer,
    IEqualityComparer<TSecond> secondEqualityComparer,
    string duplicateFirstErrorMessage,
    string duplicateSecondErrorMessage)
  {
    this._firstToSecond = (IDictionary<TFirst, TSecond>) new Dictionary<TFirst, TSecond>(firstEqualityComparer);
    this._secondToFirst = (IDictionary<TSecond, TFirst>) new Dictionary<TSecond, TFirst>(secondEqualityComparer);
    this._duplicateFirstErrorMessage = duplicateFirstErrorMessage;
    this._duplicateSecondErrorMessage = duplicateSecondErrorMessage;
  }

  public void Set(TFirst first, TSecond second)
  {
    TSecond second1;
    if (this._firstToSecond.TryGetValue(first, out second1) && !second1.Equals((object) second))
      throw new ArgumentException(this._duplicateFirstErrorMessage.FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) first));
    TFirst first1;
    if (this._secondToFirst.TryGetValue(second, out first1) && !first1.Equals((object) first))
      throw new ArgumentException(this._duplicateSecondErrorMessage.FormatWith((IFormatProvider) CultureInfo.InvariantCulture, (object) second));
    this._firstToSecond.Add(first, second);
    this._secondToFirst.Add(second, first);
  }

  public bool TryGetByFirst(TFirst first, out TSecond second)
  {
    return this._firstToSecond.TryGetValue(first, out second);
  }

  public bool TryGetBySecond(TSecond second, out TFirst first)
  {
    return this._secondToFirst.TryGetValue(second, out first);
  }
}
