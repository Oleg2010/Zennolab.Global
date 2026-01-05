// Decompiled with JetBrains decompiler
// Type: Global.SpecialForms.SplashForm
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.Utils;
using DevExpress.XtraEditors;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

#nullable disable
namespace Global.SpecialForms;

public class SplashForm : XtraForm
{
  private IContainer components;
  private LabelControl labelControl1;

  public string Message
  {
    get => this.labelControl1.Text;
    set
    {
      int width = this.MinimumSize.Width;
      this.Width = Math.Max(Convert.ToInt32(Graphics.FromImage((Image) new Bitmap(10, 10)).MeasureString(value, this.labelControl1.Font).Width + 20f), width);
      this.labelControl1.Text = value;
    }
  }

  protected override bool ShowWithoutActivation => true;

  protected override CreateParams CreateParams
  {
    get
    {
      CreateParams createParams = base.CreateParams;
      createParams.ExStyle |= 134217856 /*0x08000080*/;
      return createParams;
    }
  }

  public SplashForm() => this.InitializeComponent();

  protected override void Dispose(bool disposing)
  {
    if (disposing && this.components != null)
      this.components.Dispose();
    base.Dispose(disposing);
  }

  private void InitializeComponent()
  {
    this.labelControl1 = new LabelControl();
    this.SuspendLayout();
    this.labelControl1.Appearance.Font = new Font("Tahoma", 10f);
    this.labelControl1.Appearance.ForeColor = Color.White;
    this.labelControl1.Appearance.ImageAlign = ContentAlignment.MiddleLeft;
    this.labelControl1.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
    this.labelControl1.Appearance.TextOptions.VAlignment = VertAlignment.Center;
    this.labelControl1.AutoSizeMode = LabelAutoSizeMode.None;
    this.labelControl1.Dock = DockStyle.Fill;
    this.labelControl1.Location = new Point(0, 0);
    this.labelControl1.Name = "labelControl1";
    this.labelControl1.Size = new Size(187, 40);
    this.labelControl1.TabIndex = 0;
    this.labelControl1.Text = "---";
    this.Appearance.BackColor = Color.DimGray;
    this.Appearance.Options.UseBackColor = true;
    this.AutoScaleMode = AutoScaleMode.None;
    this.ClientSize = new Size(187, 40);
    this.MinimumSize = new Size(187, 40);
    this.Controls.Add((Control) this.labelControl1);
    this.FormBorderStyle = FormBorderStyle.None;
    this.Name = nameof (SplashForm);
    this.Opacity = 0.85;
    this.ShowInTaskbar = false;
    this.StartPosition = FormStartPosition.CenterScreen;
    this.Text = nameof (SplashForm);
    this.TopMost = true;
    this.TopLevel = true;
    this.ResumeLayout(false);
  }
}
