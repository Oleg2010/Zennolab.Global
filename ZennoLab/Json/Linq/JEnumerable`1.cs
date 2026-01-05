// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Linq.JEnumerable`1
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace Global.ZennoLab.Json.Linq;

public struct JEnumerable<T> : 
  IJEnumerable<T>,
  IEnumerable<T>,
  IEnumerable,
  IEquatable<JEnumerable<T>>
  where T : JToken
{
  public static readonly JEnumerable<T> Empty = new JEnumerable<T>(Enumerable.Empty<T>());
  private readonly IEnumerable<T> _enumerable;

  public JEnumerable(IEnumerable<T> enumerable)
  {
    ValidationUtils.ArgumentNotNull((object) enumerable, nameof (enumerable));
    this._enumerable = enumerable;
  }

  public IEnumerator<T> GetEnumerator()
  {
    return this._enumerable == null ? JEnumerable<T>.Empty.GetEnumerator() : this._enumerable.GetEnumerator();
  }

  IEnumerator IEnumerable.GetEnumerator() => (IEnumerator) this.GetEnumerator();

  public IJEnumerable<JToken> this[object key]
  {
    get
    {
      return this._enumerable == null ? (IJEnumerable<JToken>) JEnumerable<JToken>.Empty : (IJEnumerable<JToken>) new JEnumerable<JToken>(this._enumerable.Values<T, JToken>(key));
    }
  }

  public bool Equals(JEnumerable<T> other)
  {
    return object.Equals((object) this._enumerable, (object) other._enumerable);
  }

  public override bool Equals(object obj) => obj is JEnumerable<T> other && this.Equals(other);

  public override int GetHashCode()
  {
    return this._enumerable == null ? 0 : this._enumerable.GetHashCode();
  }
}
