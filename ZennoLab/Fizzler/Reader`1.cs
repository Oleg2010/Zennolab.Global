// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.Fizzler.Reader`1
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections;
using System.Collections.Generic;

#nullable disable
namespace Global.Zennolab.Fizzler;

public sealed class Reader<T> : IDisposable, IEnumerable<T>, IEnumerable
{
  private IEnumerator<T> _enumerator;
  private Stack<T> _buffer;

  public Reader(IEnumerable<T> e)
    : this(e?.GetEnumerator())
  {
  }

  public Reader(IEnumerator<T> e)
  {
    this._enumerator = e ?? throw new ArgumentNullException(nameof (e));
    this._buffer = new Stack<T>();
    this.RealRead();
  }

  public bool HasMore
  {
    get
    {
      this.EnsureAlive();
      return this._buffer.Count > 0;
    }
  }

  public void Unread(T value)
  {
    this.EnsureAlive();
    this._buffer.Push(value);
  }

  public T Read()
  {
    if (!this.HasMore)
      throw new InvalidOperationException();
    T obj = this._buffer.Pop();
    if (this._buffer.Count != 0)
      return obj;
    this.RealRead();
    return obj;
  }

  public T Peek()
  {
    if (!this.HasMore)
      throw new InvalidOperationException();
    return this._buffer.Peek();
  }

  IEnumerator IEnumerable.GetEnumerator() => (IEnumerator) this.GetEnumerator();

  public IEnumerator<T> GetEnumerator()
  {
    this.EnsureAlive();
    return this.GetEnumeratorImpl();
  }

  private IEnumerator<T> GetEnumeratorImpl()
  {
    while (this.HasMore)
      yield return this.Read();
  }

  private void RealRead()
  {
    this.EnsureAlive();
    if (!this._enumerator.MoveNext())
      return;
    this.Unread(this._enumerator.Current);
  }

  public void Close() => this.Dispose();

  void IDisposable.Dispose() => this.Dispose();

  private void Dispose()
  {
    if (this._enumerator == null)
      return;
    this._enumerator.Dispose();
    this._enumerator = (IEnumerator<T>) null;
    this._buffer = (Stack<T>) null;
  }

  private void EnsureAlive()
  {
    if (this._enumerator == null)
      throw new ObjectDisposedException(this.GetType().Name);
  }
}
