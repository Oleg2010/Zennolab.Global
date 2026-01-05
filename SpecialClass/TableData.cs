// Decompiled with JetBrains decompiler
// Type: Global.SpecialClass.TableData
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.Data;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;
using System;
using System.Collections;
using System.ComponentModel;

#nullable disable
namespace Global.SpecialClass;

public class TableData : IList, ICollection, IEnumerable, ITypedList
{
  private readonly Hashtable _data = new Hashtable();
  private readonly GridView _view;
  private readonly RepositoryItem _editor;
  private const int COL_COUNT = 256 /*0x0100*/;
  private const int ROW_COUNT = 1000;
  public Func<int, string> GetColumnCaption;

  public TableData(GridView view, RepositoryItem editor, Func<int, string> getColumnNameFunc)
  {
    this._view = view;
    this._editor = editor;
    this.GetColumnCaption = getColumnNameFunc;
    this.CreateGridDataSource();
  }

  public int Width { get; private set; }

  public int Height { get; private set; }

  public void SetCell(int row, int col, object val)
  {
    if (col + 1 > this.Width)
      this.Width = col + 1;
    if (row + 1 > this.Height)
      this.Height = row + 1;
    Hashtable hashtable1 = (Hashtable) this._data[(object) col];
    if (hashtable1 == null)
    {
      Hashtable hashtable2 = new Hashtable()
      {
        [(object) row] = val
      };
      this._data[(object) col] = (object) hashtable2;
    }
    else
      hashtable1[(object) row] = val;
  }

  public object GetCell(int row, int col) => ((Hashtable) this._data[(object) col])?[(object) row];

  private void CreateGridDataSource()
  {
    this._view.BeginDataUpdate();
    this._view.Columns.Clear();
    for (int index = 0; index < 256 /*0x0100*/; ++index)
    {
      GridColumn column = new GridColumn();
      this._view.Columns.Add(column);
      column.Caption = column.FieldName = this.GetColumnCaption(index);
      column.UnboundType = UnboundColumnType.String;
      column.Visible = true;
      column.SummaryItem.Tag = (object) column;
      column.SummaryItem.SummaryType = SummaryItemType.Custom;
      column.ColumnEdit = this._editor;
    }
    this._view.EndDataUpdate();
  }

  public IEnumerator GetEnumerator() => (IEnumerator) null;

  public void CopyTo(Array array, int index)
  {
  }

  public int Count => 1000;

  public object SyncRoot => (object) this;

  public bool IsSynchronized => true;

  public int Add(object value) => -1;

  public bool Contains(object value) => true;

  public void Clear() => this._data.Clear();

  public int IndexOf(object value) => -1;

  public void Insert(int index, object value)
  {
  }

  public void Remove(object value)
  {
  }

  public void RemoveAt(int index)
  {
  }

  public object this[int index]
  {
    get => (object) index;
    set
    {
    }
  }

  public bool IsReadOnly => false;

  public bool IsFixedSize => true;

  public string GetListName(PropertyDescriptor[] listAccessors) => string.Empty;

  public PropertyDescriptorCollection GetItemProperties(PropertyDescriptor[] listAccessors)
  {
    return (PropertyDescriptorCollection) null;
  }
}
