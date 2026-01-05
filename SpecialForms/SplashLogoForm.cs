// Decompiled with JetBrains decompiler
// Type: Global.SpecialForms.SplashLogoForm
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.Utils;
using DevExpress.XtraEditors;
using Global.Properties;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

#nullable disable
namespace Global.SpecialForms;

public class SplashLogoForm : XtraForm
{
  private const int WM_NCLBUTTONDBLCLK = 163;
  private IContainer components;
  private SplashLogoForm.HitTestTransparentLabelControl labelControl1;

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

  protected override void WndProc(ref System.Windows.Forms.Message message)
  {
    if (message.Msg == 132)
      message.Result = (IntPtr) 2;
    else if (message.Msg == 163)
      message.Result = IntPtr.Zero;
    else
      base.WndProc(ref message);
  }

  public string Message
  {
    get => "";
    set
    {
    }
  }

  public SplashLogoForm()
  {
    this.InitializeComponent();
    this.BackgroundImageStore = Variables.IsProjectMaker ? (Image) Resources.logo_pm7 : (Image) Resources.logo_zp7;
    this.labelControl1.Text = "version " + Application.ProductVersion;
  }

  protected override void Dispose(bool disposing)
  {
    if (disposing && this.components != null)
      this.components.Dispose();
    base.Dispose(disposing);
  }

  private void InitializeComponent()
  {
    this.labelControl1 = new SplashLogoForm.HitTestTransparentLabelControl();
    this.SuspendLayout();
    this.labelControl1.Appearance.Font = new Font("Microsoft Sans Serif", 10f, FontStyle.Regular, GraphicsUnit.Point, (byte) 204);
    this.labelControl1.Appearance.ForeColor = Color.White;
    this.labelControl1.Appearance.Options.UseFont = true;
    this.labelControl1.Appearance.Options.UseForeColor = true;
    this.labelControl1.Appearance.Options.UseTextOptions = true;
    this.labelControl1.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
    this.labelControl1.Appearance.TextOptions.VAlignment = VertAlignment.Center;
    this.labelControl1.AutoSizeMode = LabelAutoSizeMode.None;
    this.labelControl1.Location = new Point(0, 195);
    this.labelControl1.Name = "labelControl1";
    this.labelControl1.Size = new Size(650, 29);
    this.labelControl1.TabIndex = 0;
    this.labelControl1.Text = "version 7.0.0.0";
    this.AutoScaleMode = AutoScaleMode.None;
    this.BackgroundImageLayoutStore = ImageLayout.Tile;
    this.BackgroundImageStore = (Image) Resources.logo_zp7;
    this.ClientSize = new Size(650, 300);
    this.Controls.Add((Control) this.labelControl1);
    this.FormBorderEffect = FormBorderEffect.Shadow;
    this.FormBorderStyle = FormBorderStyle.None;
    this.MaximumSize = new Size(650, 300);
    this.MinimumSize = new Size(650, 300);
    this.Name = nameof (SplashLogoForm);
    this.ShowInTaskbar = false;
    this.StartPosition = FormStartPosition.CenterScreen;
    this.Text = "SplashForm";
    this.ResumeLayout(false);
  }

  private class HitTestTransparentLabelControl : LabelControl
  {
    protected override void WndProc(ref System.Windows.Forms.Message message)
    {
      base.WndProc(ref message);
      if (message.Msg != 132)
        return;
      message.Result = (IntPtr) -1;
    }
  }
}
