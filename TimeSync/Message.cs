// Decompiled with JetBrains decompiler
// Type: Global.TimeSync.Message
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.XtraEditors;
using Global.Properties;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

#nullable disable
namespace Global.TimeSync;

public class Message : XtraForm
{
  private IContainer components;
  private SimpleButton _simpleButton1;
  private Timer _timer;
  private MemoEdit _memoEdit1;
  private LabelControl labelControl1;
  private TableLayoutPanel tableLayoutPanel1;
  private LabelControl labelControl2;
  private LabelControl labelControl3;
  private LabelControl nowLabel;
  private LabelControl correctLabel;

  public Message()
  {
    this.InitializeComponent();
    this._memoEdit1.Text = ZennoLab_GlobalStringResources.у_вас_установлено_некорректное_вр;
    this.nowLabel.Text = DateTime.Now.ToString();
    this._timer.Interval = 300000;
    this._timer.Start();
  }

  public DateTime CorrectTime
  {
    set => this.correctLabel.Text = value.ToString();
  }

  private void TimerTick(object sender, EventArgs e)
  {
    this._timer.Stop();
    this.Close();
  }

  protected override void Dispose(bool disposing)
  {
    if (disposing && this.components != null)
      this.components.Dispose();
    base.Dispose(disposing);
  }

  private void InitializeComponent()
  {
    this.components = (IContainer) new System.ComponentModel.Container();
    this._simpleButton1 = new SimpleButton();
    this._timer = new Timer(this.components);
    this._memoEdit1 = new MemoEdit();
    this.labelControl1 = new LabelControl();
    this.tableLayoutPanel1 = new TableLayoutPanel();
    this.labelControl2 = new LabelControl();
    this.labelControl3 = new LabelControl();
    this.nowLabel = new LabelControl();
    this.correctLabel = new LabelControl();
    this._memoEdit1.Properties.BeginInit();
    this.tableLayoutPanel1.SuspendLayout();
    this.SuspendLayout();
    this._simpleButton1.Anchor = AnchorStyles.None;
    this._simpleButton1.DialogResult = DialogResult.OK;
    this._simpleButton1.Location = new Point(171, 6);
    this._simpleButton1.Name = "_simpleButton1";
    this._simpleButton1.Size = new Size(162, 23);
    this._simpleButton1.TabIndex = 2;
    this._simpleButton1.Text = "OK";
    this._timer.Tick += new EventHandler(this.TimerTick);
    this._memoEdit1.EditValue = (object) "";
    this._memoEdit1.Location = new Point(12, 100);
    this._memoEdit1.Name = "_memoEdit1";
    this._memoEdit1.Properties.ReadOnly = true;
    this._memoEdit1.Size = new Size(482, 67);
    this._memoEdit1.TabIndex = 4;
    this.labelControl1.Appearance.Font = new Font("Tahoma", 8.25f, FontStyle.Bold | FontStyle.Underline);
    this.labelControl1.Location = new Point(12, 12);
    this.labelControl1.Name = "labelControl1";
    this.labelControl1.Size = new Size(278, 13);
    this.labelControl1.TabIndex = 5;
    this.labelControl1.Text = ZennoLab_GlobalStringResources.корректное_время_для_вашего_часов;
    this.tableLayoutPanel1.ColumnCount = 3;
    this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333f));
    this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333f));
    this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33333f));
    this.tableLayoutPanel1.Controls.Add((Control) this._simpleButton1, 1, 0);
    this.tableLayoutPanel1.Dock = DockStyle.Bottom;
    this.tableLayoutPanel1.Location = new Point(0, 173);
    this.tableLayoutPanel1.Name = "tableLayoutPanel1";
    this.tableLayoutPanel1.RowCount = 1;
    this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
    this.tableLayoutPanel1.Size = new Size(504, 35);
    this.tableLayoutPanel1.TabIndex = 6;
    this.labelControl2.Appearance.Font = new Font("Tahoma", 8.25f, FontStyle.Bold | FontStyle.Underline);
    this.labelControl2.Location = new Point(12, 42);
    this.labelControl2.Name = "labelControl2";
    this.labelControl2.Size = new Size(260, 13);
    this.labelControl2.TabIndex = 7;
    this.labelControl2.Text = ZennoLab_GlobalStringResources.текущее_время_для_вашего_часового;
    this.labelControl3.Appearance.Font = new Font("Tahoma", 8.25f, FontStyle.Bold | FontStyle.Underline);
    this.labelControl3.Location = new Point(12, 81);
    this.labelControl3.Name = "labelControl3";
    this.labelControl3.Size = new Size(47, 13);
    this.labelControl3.TabIndex = 8;
    this.labelControl3.Text = ZennoLab_GlobalStringResources.ошибка;
    this.nowLabel.Appearance.Font = new Font("Tahoma", 8.25f, FontStyle.Bold | FontStyle.Underline);
    this.nowLabel.Appearance.ForeColor = Color.Red;
    this.nowLabel.Location = new Point(296, 42);
    this.nowLabel.Name = "nowLabel";
    this.nowLabel.Size = new Size(23, 13);
    this.nowLabel.TabIndex = 9;
    this.nowLabel.Text = "now";
    this.correctLabel.Appearance.Font = new Font("Tahoma", 8.25f, FontStyle.Bold | FontStyle.Underline);
    this.correctLabel.Appearance.ForeColor = Color.Green;
    this.correctLabel.Location = new Point(296, 12);
    this.correctLabel.Name = "correctLabel";
    this.correctLabel.Size = new Size(23, 13);
    this.correctLabel.TabIndex = 10;
    this.correctLabel.Text = "now";
    this.AutoScaleMode = AutoScaleMode.None;
    this.ClientSize = new Size(504, 208 /*0xD0*/);
    this.Controls.Add((Control) this.correctLabel);
    this.Controls.Add((Control) this.nowLabel);
    this.Controls.Add((Control) this.labelControl3);
    this.Controls.Add((Control) this.labelControl2);
    this.Controls.Add((Control) this.tableLayoutPanel1);
    this.Controls.Add((Control) this.labelControl1);
    this.Controls.Add((Control) this._memoEdit1);
    this.MaximizeBox = false;
    this.MinimizeBox = false;
    this.Name = nameof (Message);
    this.ShowIcon = false;
    this.StartPosition = FormStartPosition.CenterScreen;
    this.Text = nameof (Message);
    this.TopMost = true;
    this._memoEdit1.Properties.EndInit();
    this.tableLayoutPanel1.ResumeLayout(false);
    this.ResumeLayout(false);
    this.PerformLayout();
  }
}
