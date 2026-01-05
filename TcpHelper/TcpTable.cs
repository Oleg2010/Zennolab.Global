// Decompiled with JetBrains decompiler
// Type: Global.TcpHelper.TcpTable
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Collections;
using System.Collections.Generic;

#nullable disable
namespace Global.TcpHelper;

public class TcpTable : IEnumerable<TcpRow>, IEnumerable
{
  private IEnumerable<TcpRow> _tcpRows;

  public TcpTable(IEnumerable<TcpRow> tcpRows) => this._tcpRows = tcpRows;

  public IEnumerable<TcpRow> Rows => this._tcpRows;

  public IEnumerator<TcpRow> GetEnumerator() => this._tcpRows.GetEnumerator();

  IEnumerator IEnumerable.GetEnumerator() => (IEnumerator) this._tcpRows.GetEnumerator();
}
