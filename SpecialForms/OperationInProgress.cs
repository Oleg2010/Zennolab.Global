// Decompiled with JetBrains decompiler
// Type: Global.SpecialForms.OperationInProgress
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.XtraEditors;
using Global.Properties;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

#nullable disable
namespace Global.SpecialForms;

public class OperationInProgress : XtraForm
{
  private IContainer components;
  private PictureEdit pictureEdit1;
  private Label label1;

  public OperationInProgress() => this.InitializeComponent();

  protected override void Dispose(bool disposing)
  {
    if (disposing && this.components != null)
      this.components.Dispose();
    base.Dispose(disposing);
  }

  private void InitializeComponent()
  {
    ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof (OperationInProgress));
    this.pictureEdit1 = new PictureEdit();
    this.label1 = new Label();
    this.pictureEdit1.Properties.BeginInit();
    this.SuspendLayout();
    this.pictureEdit1.EditValue = componentResourceManager.GetObject("pictureEdit1.EditValue");
    this.pictureEdit1.Location = new Point(2, 2);
    this.pictureEdit1.Name = "pictureEdit1";
    this.pictureEdit1.Size = new Size(38, 38);
    this.pictureEdit1.TabIndex = 0;
    this.label1.AutoSize = true;
    this.label1.Font = new Font("Tahoma", 9.75f, FontStyle.Regular, GraphicsUnit.Point, (byte) 204);
    this.label1.Location = new Point(46, 9);
    this.label1.Name = "label1";
    this.label1.Size = new Size(223, 16 /*0x10*/);
    this.label1.TabIndex = 1;
    this.label1.Text = ZennoLab_GlobalStringResources.выполняется_операция_подождите;
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.None;
    this.ClientSize = new Size(291, 51);
    this.ControlBox = false;
    this.Controls.Add((Control) this.label1);
    this.Controls.Add((Control) this.pictureEdit1);
    this.Name = nameof (OperationInProgress);
    this.Text = ZennoLab_GlobalStringResources.выполнение_действий;
    this.pictureEdit1.Properties.EndInit();
    this.ResumeLayout(false);
    this.PerformLayout();
  }
}
