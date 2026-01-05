// Decompiled with JetBrains decompiler
// Type: Global.Plugins.PluginInfoForm
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.Utils;
using DevExpress.Utils.Design;
using DevExpress.Utils.Svg;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Global.Properties;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

#nullable disable
namespace Global.Plugins;

public class PluginInfoForm : XtraForm
{
  private string _pluginIconPath;
  private readonly Image _defaultPluginImage;
  private IContainer components;
  private TableLayoutPanel tableLayoutPanel1;
  private TableLayoutPanel tlpForumLink;
  private TableLayoutPanel tlpNameAndVersion;
  private PictureEdit peIcon;
  private TableLayoutPanel tlpUpdate;
  private LabelControl lblName;
  private LabelControl labelControl1;
  private LabelControl lblVersion;
  private PictureEdit pictureEdit2;
  private HyperlinkLabelControl linkForum;
  private TableLayoutPanel tlpEmail;
  private PictureEdit pictureEdit3;
  private LabelControl labelControl2;
  private LabelControl labelControl3;
  private LabelControl labelControl4;
  private LabelControl lblUpdate;
  private LabelControl lblZpVersion;
  private MemoEdit meDescription;
  private SimpleButton sbOk;
  private TextEdit teEmail;

  public Image PluginIcon
  {
    get => this.peIcon.EditValue as Image;
    set => this.peIcon.EditValue = (object) value;
  }

  public string PluginIconPath
  {
    get => this._pluginIconPath;
    set
    {
      Image pluginIcon = this.PluginIcon;
      try
      {
        if (!string.IsNullOrEmpty(value) && File.Exists(value))
        {
          Icon icon;
          this.TryGetIcon(value, new Size(32 /*0x20*/, 32 /*0x20*/), out icon);
          this.PluginIcon = (icon != null ? (Image) icon.ToBitmap() : (Image) null) ?? Image.FromFile(value);
          this._pluginIconPath = value;
        }
        else
        {
          this._pluginIconPath = string.Empty;
          this.PluginIcon = this._defaultPluginImage;
        }
      }
      catch
      {
        this._pluginIconPath = string.Empty;
        this.PluginIcon = this._defaultPluginImage;
      }
      finally
      {
        pluginIcon?.Dispose();
      }
    }
  }

  public string PluginName
  {
    get => this.lblName.Text;
    set
    {
      string str = value;
      if (str.Length > 20)
        str = str.Substring(0, 20) + "...";
      this.Text = str;
      this.lblName.Text = str;
    }
  }

  public string PluginVersion
  {
    get => this.lblVersion.Text;
    set => this.lblVersion.Text = value;
  }

  public string AuthorEmail
  {
    get => this.teEmail.Text;
    set
    {
      this.teEmail.Text = value;
      this.tlpEmail.Visible = !string.IsNullOrEmpty(value);
    }
  }

  public string ForumLink
  {
    get => this.linkForum.Text;
    set
    {
      this.linkForum.Text = string.Format(ZennoLab_GlobalStringResources.href0обсудить_на_форумеhref, (object) value);
      this.tlpForumLink.Visible = !string.IsNullOrEmpty(value);
    }
  }

  public string LastUpdate
  {
    get => this.lblUpdate.Text;
    set => this.lblUpdate.Text = value;
  }

  public string MinVersion
  {
    get => this.lblZpVersion.Text;
    set
    {
      this.lblZpVersion.Text = string.Format(ZennoLab_GlobalStringResources._0_и_выше, (object) value);
    }
  }

  public string PluginDescription
  {
    get => this.meDescription.Text;
    set
    {
      this.meDescription.Text = value;
      this.meDescription.Visible = !string.IsNullOrEmpty(value);
    }
  }

  public PluginInfoForm()
  {
    this.InitializeComponent();
    this.teEmail.ReadOnly = true;
    this.meDescription.ReadOnly = true;
    this.Icon = Resources.pluginDefaultIcon;
    this._defaultPluginImage = new SvgBitmap(Resources.actionPlugin).Render(new Size(24, 24), (ISvgPaletteProvider) null);
  }

  public void Init(PluginInfoModel pluginInfo)
  {
    this.PluginName = pluginInfo.PluginName;
    this.PluginVersion = pluginInfo.PluginVersion;
    this.AuthorEmail = pluginInfo.AuthorEmail;
    this.ForumLink = pluginInfo.ForumLink;
    this.LastUpdate = pluginInfo.LastUpdate.ToString("d", (IFormatProvider) CultureInfo.CurrentCulture);
    this.MinVersion = pluginInfo.MinVersion;
    this.PluginDescription = pluginInfo.PluginDescription;
    this.PluginIcon = this._defaultPluginImage;
  }

  private void SbOk_Click(object sender, EventArgs e) => this.Close();

  private void LinkForum_Click(object sender, HyperlinkClickEventArgs e)
  {
    this.linkForum.LinkVisited = true;
    string fileName = e.Link;
    if (!fileName.StartsWith("http://") && !fileName.StartsWith("https://"))
      fileName = "https://" + fileName;
    Process.Start(fileName);
  }

  private void TryGetIcon(string path, Size size, out Icon icon)
  {
    try
    {
      icon = new Icon(path, size);
    }
    catch
    {
      icon = (Icon) null;
    }
  }

  protected override void Dispose(bool disposing)
  {
    if (disposing && this.components != null)
      this.components.Dispose();
    base.Dispose(disposing);
  }

  private void InitializeComponent()
  {
    this.tableLayoutPanel1 = new TableLayoutPanel();
    this.tlpNameAndVersion = new TableLayoutPanel();
    this.peIcon = new PictureEdit();
    this.lblName = new LabelControl();
    this.labelControl1 = new LabelControl();
    this.lblVersion = new LabelControl();
    this.tlpEmail = new TableLayoutPanel();
    this.pictureEdit3 = new PictureEdit();
    this.labelControl2 = new LabelControl();
    this.teEmail = new TextEdit();
    this.tlpForumLink = new TableLayoutPanel();
    this.linkForum = new HyperlinkLabelControl();
    this.pictureEdit2 = new PictureEdit();
    this.tlpUpdate = new TableLayoutPanel();
    this.labelControl3 = new LabelControl();
    this.labelControl4 = new LabelControl();
    this.lblUpdate = new LabelControl();
    this.lblZpVersion = new LabelControl();
    this.meDescription = new MemoEdit();
    this.sbOk = new SimpleButton();
    this.tableLayoutPanel1.SuspendLayout();
    this.tlpNameAndVersion.SuspendLayout();
    this.peIcon.Properties.BeginInit();
    this.tlpEmail.SuspendLayout();
    this.pictureEdit3.Properties.BeginInit();
    this.teEmail.Properties.BeginInit();
    this.tlpForumLink.SuspendLayout();
    this.pictureEdit2.Properties.BeginInit();
    this.tlpUpdate.SuspendLayout();
    this.meDescription.Properties.BeginInit();
    this.SuspendLayout();
    this.tableLayoutPanel1.AutoSize = true;
    this.tableLayoutPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
    this.tableLayoutPanel1.ColumnCount = 1;
    this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
    this.tableLayoutPanel1.Controls.Add((Control) this.tlpNameAndVersion, 0, 0);
    this.tableLayoutPanel1.Controls.Add((Control) this.tlpEmail, 0, 1);
    this.tableLayoutPanel1.Controls.Add((Control) this.tlpForumLink, 0, 2);
    this.tableLayoutPanel1.Controls.Add((Control) this.tlpUpdate, 0, 3);
    this.tableLayoutPanel1.Controls.Add((Control) this.meDescription, 0, 4);
    this.tableLayoutPanel1.Controls.Add((Control) this.sbOk, 0, 5);
    this.tableLayoutPanel1.Dock = DockStyle.Fill;
    this.tableLayoutPanel1.Location = new Point(15, 10);
    this.tableLayoutPanel1.Margin = new Padding(0);
    this.tableLayoutPanel1.Name = "tableLayoutPanel1";
    this.tableLayoutPanel1.RowCount = 6;
    this.tableLayoutPanel1.RowStyles.Add(new RowStyle());
    this.tableLayoutPanel1.RowStyles.Add(new RowStyle());
    this.tableLayoutPanel1.RowStyles.Add(new RowStyle());
    this.tableLayoutPanel1.RowStyles.Add(new RowStyle());
    this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
    this.tableLayoutPanel1.RowStyles.Add(new RowStyle());
    this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
    this.tableLayoutPanel1.Size = new Size(391, 307);
    this.tableLayoutPanel1.TabIndex = 0;
    this.tlpNameAndVersion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
    this.tlpNameAndVersion.ColumnCount = 4;
    this.tlpNameAndVersion.ColumnStyles.Add(new ColumnStyle());
    this.tlpNameAndVersion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
    this.tlpNameAndVersion.ColumnStyles.Add(new ColumnStyle());
    this.tlpNameAndVersion.ColumnStyles.Add(new ColumnStyle());
    this.tlpNameAndVersion.Controls.Add((Control) this.peIcon, 0, 0);
    this.tlpNameAndVersion.Controls.Add((Control) this.lblName, 1, 0);
    this.tlpNameAndVersion.Controls.Add((Control) this.labelControl1, 2, 0);
    this.tlpNameAndVersion.Controls.Add((Control) this.lblVersion, 3, 0);
    this.tlpNameAndVersion.Location = new Point(0, 0);
    this.tlpNameAndVersion.Margin = new Padding(0);
    this.tlpNameAndVersion.Name = "tlpNameAndVersion";
    this.tlpNameAndVersion.RowCount = 1;
    this.tlpNameAndVersion.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
    this.tlpNameAndVersion.Size = new Size(391, 42);
    this.tlpNameAndVersion.TabIndex = 0;
    this.peIcon.Anchor = AnchorStyles.Left;
    this.peIcon.Cursor = Cursors.Default;
    this.peIcon.EditValue = (object) Resources.actionPlugin;
    this.peIcon.Location = new Point(3, 3);
    this.peIcon.Name = "peIcon";
    this.peIcon.Properties.AllowFocused = false;
    this.peIcon.Properties.Appearance.BackColor = Color.Transparent;
    this.peIcon.Properties.Appearance.ForeColor = Color.Transparent;
    this.peIcon.Properties.Appearance.Options.UseBackColor = true;
    this.peIcon.Properties.Appearance.Options.UseForeColor = true;
    this.peIcon.Properties.BorderStyle = BorderStyles.NoBorder;
    this.peIcon.Properties.NullText = " ";
    this.peIcon.Properties.ShowCameraMenuItem = CameraMenuItemVisibility.Auto;
    this.peIcon.Properties.ShowMenu = false;
    this.peIcon.Properties.SizeMode = PictureSizeMode.Squeeze;
    this.peIcon.Size = new Size(36, 36);
    this.peIcon.TabIndex = 0;
    this.peIcon.TabStop = true;
    this.lblName.Anchor = AnchorStyles.Left;
    this.lblName.Appearance.Font = new Font("Tahoma", 9f, FontStyle.Bold);
    this.lblName.Appearance.Options.UseFont = true;
    this.lblName.Location = new Point(45, 14);
    this.lblName.Name = "lblName";
    this.lblName.Size = new Size(33, 14);
    this.lblName.TabIndex = 1;
    this.lblName.Text = "Name";
    this.labelControl1.Anchor = AnchorStyles.Left;
    this.labelControl1.Location = new Point(307, 14);
    this.labelControl1.Name = "labelControl1";
    this.labelControl1.Size = new Size(39, 13);
    this.labelControl1.TabIndex = 2;
    this.labelControl1.Text = ZennoLab_GlobalStringResources.версия;
    this.lblVersion.Anchor = AnchorStyles.Left;
    this.lblVersion.Location = new Point(352, 14);
    this.lblVersion.Name = "lblVersion";
    this.lblVersion.Size = new Size(36, 13);
    this.lblVersion.TabIndex = 3;
    this.lblVersion.Text = "1.0.0.1";
    this.tlpEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
    this.tlpEmail.ColumnCount = 3;
    this.tlpEmail.ColumnStyles.Add(new ColumnStyle());
    this.tlpEmail.ColumnStyles.Add(new ColumnStyle());
    this.tlpEmail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
    this.tlpEmail.Controls.Add((Control) this.pictureEdit3, 0, 0);
    this.tlpEmail.Controls.Add((Control) this.labelControl2, 1, 0);
    this.tlpEmail.Controls.Add((Control) this.teEmail, 2, 0);
    this.tlpEmail.Location = new Point(0, 42);
    this.tlpEmail.Margin = new Padding(0);
    this.tlpEmail.Name = "tlpEmail";
    this.tlpEmail.RowCount = 1;
    this.tlpEmail.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
    this.tlpEmail.Size = new Size(391, 30);
    this.tlpEmail.TabIndex = 3;
    this.tlpEmail.Visible = false;
    this.pictureEdit3.Anchor = AnchorStyles.Left;
    this.pictureEdit3.Cursor = Cursors.Default;
    this.pictureEdit3.EditValue = (object) Resources.old_email;
    this.pictureEdit3.Location = new Point(3, 5);
    this.pictureEdit3.Name = "pictureEdit3";
    this.pictureEdit3.Properties.AllowFocused = false;
    this.pictureEdit3.Properties.Appearance.BackColor = Color.Transparent;
    this.pictureEdit3.Properties.Appearance.Options.UseBackColor = true;
    this.pictureEdit3.Properties.BorderStyle = BorderStyles.NoBorder;
    this.pictureEdit3.Properties.ShowCameraMenuItem = CameraMenuItemVisibility.Auto;
    this.pictureEdit3.Size = new Size(20, 20);
    this.pictureEdit3.TabIndex = 3;
    this.labelControl2.Anchor = AnchorStyles.Left;
    this.labelControl2.Location = new Point(29, 8);
    this.labelControl2.Name = "labelControl2";
    this.labelControl2.Size = new Size(91, 13);
    this.labelControl2.TabIndex = 4;
    this.labelControl2.Text = ZennoLab_GlobalStringResources.написать_автору;
    this.teEmail.Anchor = AnchorStyles.Left;
    this.teEmail.Location = new Point(126, 5);
    this.teEmail.Name = "teEmail";
    this.teEmail.Properties.AllowFocused = false;
    this.teEmail.Properties.ReadOnly = true;
    this.teEmail.Size = new Size(165, 20);
    this.teEmail.TabIndex = 5;
    this.teEmail.TabStop = false;
    this.tlpForumLink.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
    this.tlpForumLink.ColumnCount = 2;
    this.tlpForumLink.ColumnStyles.Add(new ColumnStyle());
    this.tlpForumLink.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
    this.tlpForumLink.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20f));
    this.tlpForumLink.Controls.Add((Control) this.linkForum, 1, 0);
    this.tlpForumLink.Controls.Add((Control) this.pictureEdit2, 0, 0);
    this.tlpForumLink.Location = new Point(0, 72);
    this.tlpForumLink.Margin = new Padding(0);
    this.tlpForumLink.Name = "tlpForumLink";
    this.tlpForumLink.RowCount = 1;
    this.tlpForumLink.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
    this.tlpForumLink.Size = new Size(391, 30);
    this.tlpForumLink.TabIndex = 1;
    this.tlpForumLink.Visible = false;
    this.linkForum.Anchor = AnchorStyles.Left;
    this.linkForum.Cursor = Cursors.Hand;
    this.linkForum.Location = new Point(31 /*0x1F*/, 8);
    this.linkForum.Margin = new Padding(5, 3, 3, 3);
    this.linkForum.Name = "linkForum";
    this.linkForum.Size = new Size(106, 13);
    this.linkForum.TabIndex = 2;
    this.linkForum.Text = ZennoLab_GlobalStringResources.hrefобсудить_на_форумеhref;
    this.linkForum.HyperlinkClick += new HyperlinkClickEventHandler(this.LinkForum_Click);
    this.pictureEdit2.Anchor = AnchorStyles.Left;
    this.pictureEdit2.Cursor = Cursors.Default;
    this.pictureEdit2.EditValue = (object) Resources.old_zennolab16;
    this.pictureEdit2.Location = new Point(3, 5);
    this.pictureEdit2.Name = "pictureEdit2";
    this.pictureEdit2.Properties.AllowFocused = false;
    this.pictureEdit2.Properties.Appearance.BackColor = Color.Transparent;
    this.pictureEdit2.Properties.Appearance.Options.UseBackColor = true;
    this.pictureEdit2.Properties.BorderStyle = BorderStyles.NoBorder;
    this.pictureEdit2.Properties.ShowCameraMenuItem = CameraMenuItemVisibility.Auto;
    this.pictureEdit2.Size = new Size(20, 20);
    this.pictureEdit2.TabIndex = 0;
    this.tlpUpdate.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
    this.tlpUpdate.ColumnCount = 2;
    this.tlpUpdate.ColumnStyles.Add(new ColumnStyle());
    this.tlpUpdate.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
    this.tlpUpdate.Controls.Add((Control) this.labelControl3, 0, 0);
    this.tlpUpdate.Controls.Add((Control) this.labelControl4, 1, 0);
    this.tlpUpdate.Controls.Add((Control) this.lblUpdate, 0, 1);
    this.tlpUpdate.Controls.Add((Control) this.lblZpVersion, 1, 1);
    this.tlpUpdate.Location = new Point(0, 112 /*0x70*/);
    this.tlpUpdate.Margin = new Padding(0, 10, 0, 10);
    this.tlpUpdate.Name = "tlpUpdate";
    this.tlpUpdate.RowCount = 2;
    this.tlpUpdate.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
    this.tlpUpdate.RowStyles.Add(new RowStyle(SizeType.Absolute, 20f));
    this.tlpUpdate.Size = new Size(391, 40);
    this.tlpUpdate.TabIndex = 2;
    this.labelControl3.Location = new Point(3, 3);
    this.labelControl3.Name = "labelControl3";
    this.labelControl3.Size = new Size(54, 13);
    this.labelControl3.TabIndex = 0;
    this.labelControl3.Text = ZennoLab_GlobalStringResources.обновлен;
    this.labelControl4.Location = new Point(102, 3);
    this.labelControl4.Margin = new Padding(40, 3, 3, 3);
    this.labelControl4.Name = "labelControl4";
    this.labelControl4.Size = new Size(103, 13);
    this.labelControl4.TabIndex = 1;
    this.labelControl4.Text = ZennoLab_GlobalStringResources.версия_zennoposter;
    this.lblUpdate.Location = new Point(3, 23);
    this.lblUpdate.Name = "lblUpdate";
    this.lblUpdate.Size = new Size(56, 13);
    this.lblUpdate.TabIndex = 2;
    this.lblUpdate.Text = "01.01.0001";
    this.lblZpVersion.Location = new Point(102, 23);
    this.lblZpVersion.Margin = new Padding(40, 3, 3, 3);
    this.lblZpVersion.Name = "lblZpVersion";
    this.lblZpVersion.Size = new Size(82, 13);
    this.lblZpVersion.TabIndex = 3;
    this.lblZpVersion.Text = ZennoLab_GlobalStringResources._52000_и_выше;
    this.meDescription.Dock = DockStyle.Fill;
    this.meDescription.Location = new Point(3, 165);
    this.meDescription.Name = "meDescription";
    this.meDescription.Properties.AllowFocused = false;
    this.meDescription.Properties.Appearance.BackColor = SystemColors.Window;
    this.meDescription.Properties.Appearance.Options.UseBackColor = true;
    this.meDescription.Properties.ReadOnly = true;
    this.meDescription.Size = new Size(385, 96 /*0x60*/);
    this.meDescription.TabIndex = 5;
    this.meDescription.Visible = false;
    this.sbOk.Anchor = AnchorStyles.Top | AnchorStyles.Right;
    this.sbOk.Location = new Point(268, 274);
    this.sbOk.Margin = new Padding(3, 10, 3, 3);
    this.sbOk.Name = "sbOk";
    this.sbOk.Size = new Size(120, 30);
    this.sbOk.TabIndex = 6;
    this.sbOk.Text = ZennoLab_GlobalStringResources.ок;
    this.sbOk.Click += new EventHandler(this.SbOk_Click);
    this.AutoScaleDimensions = new SizeF(6f, 13f);
    this.AutoScaleMode = AutoScaleMode.Font;
    this.AutoSize = true;
    this.AutoSizeMode = AutoSizeMode.GrowAndShrink;
    this.ClientSize = new Size(421, 332);
    this.Controls.Add((Control) this.tableLayoutPanel1);
    this.FormBorderStyle = FormBorderStyle.FixedSingle;
    this.MaximizeBox = false;
    this.MinimizeBox = false;
    this.Name = nameof (PluginInfoForm);
    this.Padding = new Padding(15, 10, 15, 15);
    this.StartPosition = FormStartPosition.CenterParent;
    this.Text = nameof (PluginInfoForm);
    this.tableLayoutPanel1.ResumeLayout(false);
    this.tlpNameAndVersion.ResumeLayout(false);
    this.tlpNameAndVersion.PerformLayout();
    this.peIcon.Properties.EndInit();
    this.tlpEmail.ResumeLayout(false);
    this.tlpEmail.PerformLayout();
    this.pictureEdit3.Properties.EndInit();
    this.teEmail.Properties.EndInit();
    this.tlpForumLink.ResumeLayout(false);
    this.tlpForumLink.PerformLayout();
    this.pictureEdit2.Properties.EndInit();
    this.tlpUpdate.ResumeLayout(false);
    this.tlpUpdate.PerformLayout();
    this.meDescription.Properties.EndInit();
    this.ResumeLayout(false);
    this.PerformLayout();
  }
}
