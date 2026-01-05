// Decompiled with JetBrains decompiler
// Type: Global.UserAuth.GetAuthCredentials
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Global.Properties;
using Global.ZennoExtensions;
using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Http.Headers;
using System.Reflection;
using System.Text;
using System.Web;
using System.Windows.Forms;
using System.Xml;

#nullable disable
namespace Global.UserAuth;

public class GetAuthCredentials : XtraForm
{
  private bool _isHash;
  private bool _isLoginChanged;
  private readonly string _login = "";
  private readonly string _resolvedLogin = "";
  private IContainer components;
  private LabelControl labelControl2;
  private TextEdit teLogin;
  private TextEdit tePass;
  private Panel panel1;
  private SimpleButton sbCancel;
  private SimpleButton sbOk;
  private TableLayoutPanel tableLayoutPanel2;
  private TableLayoutPanel tableLayoutPanel4;
  private TableLayoutPanel tableLayoutPanel3;
  private LabelControl labelControl1;
  private PictureEdit pictureEdit1;
  private PictureEdit pictureEdit2;
  private HyperLinkEdit hleForgetPassword;
  private TableLayoutPanel tableLayoutPanel1;

  public GetAuthCredentials(string address, string authSeed)
  {
    this.InitializeComponent();
    this.hleForgetPassword.OpenLink += (OpenLinkEventHandler) ((o, e) => e.EditValue = (object) "https://userarea.zennolab.com/lk/ForgetPassword.aspx");
    string login;
    string passwordHash;
    if (UserAuthInfo.GetAuthInfoFromRegistry("ZennoLab", out login, out passwordHash))
    {
      this._isHash = !string.IsNullOrEmpty(passwordHash);
      this._login = login;
      this._resolvedLogin = this.ResolveLogin(address, login, authSeed);
      this.teLogin.EditValue = (object) this._resolvedLogin;
      this.tePass.EditValue = (object) (passwordHash ?? "");
    }
    this.tePass.TextChanged += new EventHandler(this.TePassOnTextChanged);
    this.teLogin.TextChanged += new EventHandler(this.TeLoginOnTextChanged);
    this.teLogin.GotFocus += new EventHandler(this.TeLoginGotFocus);
    this.teLogin.LostFocus += new EventHandler(this.TeLoginLostFocus);
  }

  private string ResolveLogin(string address, string login, string authSeed)
  {
    try
    {
      HttpWebRequest http = WebRequest.CreateHttp(address + "/ResolveLogin");
      byte[] bytes = Encoding.ASCII.GetBytes($"login={HttpUtility.UrlEncode(login)}&authSeed={HttpUtility.UrlEncode(authSeed)}");
      http.Method = "POST";
      http.ContentType = "application/x-www-form-urlencoded";
      http.ContentLength = (long) bytes.Length;
      http.Timeout = 90000;
      http.UserAgent = new ProductInfoHeaderValue("ZennoPosterCredential", $"{Assembly.GetEntryAssembly().GetName().Version}").ToString();
      using (Stream requestStream = http.GetRequestStream())
        requestStream.Write(bytes, 0, bytes.Length);
      string end = new StreamReader(http.GetResponse().GetResponseStream()).ReadToEnd();
      XmlDocument xmlDocument = new XmlDocument();
      xmlDocument.LoadXml(end);
      XmlElement xmlElement = xmlDocument["string"];
      if (xmlElement == null)
        return login;
      string[] strArray = xmlElement.InnerText.Split(':');
      if (strArray.Length > 1)
      {
        if (strArray[0] == "OK")
          return strArray[1];
      }
    }
    catch
    {
      return login;
    }
    return login;
  }

  private void TePassOnTextChanged(object sender, EventArgs eventArgs) => this._isHash = false;

  private void TeLoginOnTextChanged(object sender, EventArgs eventArgs)
  {
    this._isLoginChanged = true;
  }

  private void TeLoginGotFocus(object sender, EventArgs eventArgs)
  {
    if (this._isLoginChanged)
      return;
    this.teLogin.Text = string.Empty;
  }

  private void TeLoginLostFocus(object sender, EventArgs eventArgs)
  {
    if (!string.IsNullOrEmpty(this.teLogin.Text))
      return;
    this.teLogin.Text = this._resolvedLogin;
    this._isLoginChanged = false;
  }

  private void SbOkClick(object sender, EventArgs e)
  {
    string passwordHash = this._isHash ? this.tePass.EditValue.ToString() : this.tePass.EditValue.ToString().GetMD5Hash();
    if (!UserAuthInfo.StoreAuthInfoToRegistry("ZennoLab", this._isLoginChanged ? this.teLogin.EditValue.ToString() : this._login, passwordHash, true))
    {
      int num = (int) XtraMessageBox.Show(ZennoLab_GlobalStringResources.не_могу_сохранить_данные_учетной_, ZennoLab_GlobalStringResources.ошибкаbb2a335d_c795_434f_859f_b77a16cf8e29, MessageBoxButtons.OK, MessageBoxIcon.Hand);
    }
    else
    {
      this.DialogResult = DialogResult.OK;
      this.Close();
    }
  }

  private void TePassKeyDown(object sender, KeyEventArgs e)
  {
    if (e.KeyCode != Keys.Return)
      return;
    this.SbOkClick((object) this, (EventArgs) null);
  }

  protected override void Dispose(bool disposing)
  {
    if (disposing && this.components != null)
      this.components.Dispose();
    base.Dispose(disposing);
  }

  private void InitializeComponent()
  {
    this.teLogin = new TextEdit();
    this.tePass = new TextEdit();
    this.panel1 = new Panel();
    this.tableLayoutPanel1 = new TableLayoutPanel();
    this.sbOk = new SimpleButton();
    this.sbCancel = new SimpleButton();
    this.labelControl2 = new LabelControl();
    this.tableLayoutPanel2 = new TableLayoutPanel();
    this.tableLayoutPanel4 = new TableLayoutPanel();
    this.pictureEdit2 = new PictureEdit();
    this.tableLayoutPanel3 = new TableLayoutPanel();
    this.labelControl1 = new LabelControl();
    this.pictureEdit1 = new PictureEdit();
    this.hleForgetPassword = new HyperLinkEdit();
    this.teLogin.Properties.BeginInit();
    this.tePass.Properties.BeginInit();
    this.panel1.SuspendLayout();
    this.tableLayoutPanel1.SuspendLayout();
    this.tableLayoutPanel2.SuspendLayout();
    this.tableLayoutPanel4.SuspendLayout();
    this.pictureEdit2.Properties.BeginInit();
    this.tableLayoutPanel3.SuspendLayout();
    this.pictureEdit1.Properties.BeginInit();
    this.hleForgetPassword.Properties.BeginInit();
    this.SuspendLayout();
    this.teLogin.Dock = DockStyle.Fill;
    this.teLogin.Location = new Point(3, 39);
    this.teLogin.Name = "teLogin";
    this.teLogin.Properties.Appearance.Font = new Font("Tahoma", 11.25f, FontStyle.Regular, GraphicsUnit.Point, (byte) 204);
    this.teLogin.Properties.Appearance.Options.UseFont = true;
    this.teLogin.Properties.Mask.BeepOnError = true;
    this.teLogin.Size = new Size(330, 24);
    this.teLogin.TabIndex = 2;
    this.tePass.Dock = DockStyle.Fill;
    this.tePass.Location = new Point(3, 105);
    this.tePass.Name = "tePass";
    this.tePass.Properties.Appearance.Font = new Font("Tahoma", 12f, FontStyle.Regular, GraphicsUnit.Point, (byte) 204);
    this.tePass.Properties.Appearance.Options.UseFont = true;
    this.tePass.Properties.PasswordChar = '*';
    this.tePass.Size = new Size(330, 26);
    this.tePass.TabIndex = 3;
    this.tePass.KeyDown += new KeyEventHandler(this.TePassKeyDown);
    this.panel1.Controls.Add((Control) this.tableLayoutPanel1);
    this.panel1.Dock = DockStyle.Fill;
    this.panel1.Location = new Point(0, 158);
    this.panel1.Margin = new Padding(0);
    this.panel1.Name = "panel1";
    this.panel1.Size = new Size(336, 43);
    this.panel1.TabIndex = 23;
    this.tableLayoutPanel1.ColumnCount = 2;
    this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
    this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
    this.tableLayoutPanel1.Controls.Add((Control) this.sbOk, 0, 0);
    this.tableLayoutPanel1.Controls.Add((Control) this.sbCancel, 1, 0);
    this.tableLayoutPanel1.Dock = DockStyle.Left;
    this.tableLayoutPanel1.Location = new Point(0, 0);
    this.tableLayoutPanel1.Name = "tableLayoutPanel1";
    this.tableLayoutPanel1.RowCount = 1;
    this.tableLayoutPanel1.RowStyles.Add(new RowStyle());
    this.tableLayoutPanel1.Size = new Size(162, 43);
    this.tableLayoutPanel1.TabIndex = 20;
    this.sbOk.Anchor = AnchorStyles.Top | AnchorStyles.Right;
    this.sbOk.Location = new Point(3, 3);
    this.sbOk.Name = "sbOk";
    this.sbOk.Size = new Size(75, 23);
    this.sbOk.TabIndex = 0;
    this.sbOk.Text = "Ok";
    this.sbOk.Click += new EventHandler(this.SbOkClick);
    this.sbCancel.DialogResult = DialogResult.Cancel;
    this.sbCancel.Location = new Point(84, 3);
    this.sbCancel.Name = "sbCancel";
    this.sbCancel.Size = new Size(75, 23);
    this.sbCancel.TabIndex = 4;
    this.sbCancel.Text = "Cancel";
    this.labelControl2.Appearance.Font = new Font("Tahoma", 9f);
    this.labelControl2.Appearance.Options.UseFont = true;
    this.labelControl2.Dock = DockStyle.Fill;
    this.labelControl2.Location = new Point(3, 3);
    this.labelControl2.Name = "labelControl2";
    this.labelControl2.Size = new Size(41, 24);
    this.labelControl2.TabIndex = 21;
    this.labelControl2.Text = ZennoLab_GlobalStringResources.пароль;
    this.tableLayoutPanel2.ColumnCount = 1;
    this.tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
    this.tableLayoutPanel2.Controls.Add((Control) this.teLogin, 0, 1);
    this.tableLayoutPanel2.Controls.Add((Control) this.tableLayoutPanel4, 0, 2);
    this.tableLayoutPanel2.Controls.Add((Control) this.panel1, 0, 5);
    this.tableLayoutPanel2.Controls.Add((Control) this.tableLayoutPanel3, 0, 0);
    this.tableLayoutPanel2.Controls.Add((Control) this.tePass, 0, 3);
    this.tableLayoutPanel2.Controls.Add((Control) this.hleForgetPassword, 0, 4);
    this.tableLayoutPanel2.Dock = DockStyle.Fill;
    this.tableLayoutPanel2.Location = new Point(0, 0);
    this.tableLayoutPanel2.Name = "tableLayoutPanel2";
    this.tableLayoutPanel2.RowCount = 6;
    this.tableLayoutPanel2.RowStyles.Add(new RowStyle());
    this.tableLayoutPanel2.RowStyles.Add(new RowStyle());
    this.tableLayoutPanel2.RowStyles.Add(new RowStyle());
    this.tableLayoutPanel2.RowStyles.Add(new RowStyle());
    this.tableLayoutPanel2.RowStyles.Add(new RowStyle());
    this.tableLayoutPanel2.RowStyles.Add(new RowStyle());
    this.tableLayoutPanel2.Size = new Size(336, 201);
    this.tableLayoutPanel2.TabIndex = 20;
    this.tableLayoutPanel4.ColumnCount = 2;
    this.tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle());
    this.tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle());
    this.tableLayoutPanel4.Controls.Add((Control) this.pictureEdit2, 1, 0);
    this.tableLayoutPanel4.Controls.Add((Control) this.labelControl2, 0, 0);
    this.tableLayoutPanel4.Dock = DockStyle.Fill;
    this.tableLayoutPanel4.Location = new Point(3, 69);
    this.tableLayoutPanel4.Name = "tableLayoutPanel4";
    this.tableLayoutPanel4.RowCount = 1;
    this.tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
    this.tableLayoutPanel4.Size = new Size(330, 30);
    this.tableLayoutPanel4.TabIndex = 22;
    this.pictureEdit2.Cursor = Cursors.Default;
    this.pictureEdit2.EditValue = (object) Resources.help;
    this.pictureEdit2.Location = new Point(50, 3);
    this.pictureEdit2.Name = "pictureEdit2";
    this.pictureEdit2.Properties.Appearance.BackColor = Color.Transparent;
    this.pictureEdit2.Properties.Appearance.Options.UseBackColor = true;
    this.pictureEdit2.Properties.BorderStyle = BorderStyles.NoBorder;
    this.pictureEdit2.Properties.ShowCameraMenuItem = CameraMenuItemVisibility.Auto;
    this.pictureEdit2.Properties.ZoomAccelerationFactor = 1.0;
    this.pictureEdit2.Size = new Size(24, 24);
    this.pictureEdit2.TabIndex = 20;
    this.pictureEdit2.ToolTip = ZennoLab_GlobalStringResources.укажите_свой_пароль_от_userareaпа;
    this.tableLayoutPanel3.ColumnCount = 2;
    this.tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle());
    this.tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
    this.tableLayoutPanel3.Controls.Add((Control) this.labelControl1, 0, 0);
    this.tableLayoutPanel3.Controls.Add((Control) this.pictureEdit1, 1, 0);
    this.tableLayoutPanel3.Dock = DockStyle.Fill;
    this.tableLayoutPanel3.Location = new Point(3, 3);
    this.tableLayoutPanel3.Name = "tableLayoutPanel3";
    this.tableLayoutPanel3.RowCount = 1;
    this.tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
    this.tableLayoutPanel3.Size = new Size(330, 30);
    this.tableLayoutPanel3.TabIndex = 24;
    this.labelControl1.Appearance.Font = new Font("Tahoma", 9f);
    this.labelControl1.Appearance.Options.UseFont = true;
    this.labelControl1.Dock = DockStyle.Fill;
    this.labelControl1.Location = new Point(3, 3);
    this.labelControl1.Name = "labelControl1";
    this.labelControl1.Size = new Size(111, 24);
    this.labelControl1.TabIndex = 20;
    this.labelControl1.Text = ZennoLab_GlobalStringResources.электронная_почта;
    this.pictureEdit1.Cursor = Cursors.Default;
    this.pictureEdit1.EditValue = (object) Resources.help;
    this.pictureEdit1.Location = new Point(120, 3);
    this.pictureEdit1.Name = "pictureEdit1";
    this.pictureEdit1.Properties.Appearance.BackColor = Color.Transparent;
    this.pictureEdit1.Properties.Appearance.Options.UseBackColor = true;
    this.pictureEdit1.Properties.BorderStyle = BorderStyles.NoBorder;
    this.pictureEdit1.Properties.ShowCameraMenuItem = CameraMenuItemVisibility.Auto;
    this.pictureEdit1.Properties.ZoomAccelerationFactor = 1.0;
    this.pictureEdit1.Size = new Size(22, 24);
    this.pictureEdit1.TabIndex = 21;
    this.pictureEdit1.ToolTip = ZennoLab_GlobalStringResources.укажите_свой_email_от_userarea;
    this.hleForgetPassword.Dock = DockStyle.Right;
    this.hleForgetPassword.EditValue = (object) ZennoLab_GlobalStringResources.забыли_пароль;
    this.hleForgetPassword.Location = new Point(231, 137);
    this.hleForgetPassword.Name = "hleForgetPassword";
    this.hleForgetPassword.Properties.AllowFocused = false;
    this.hleForgetPassword.Properties.Appearance.BackColor = Color.Transparent;
    this.hleForgetPassword.Properties.Appearance.Font = new Font("Tahoma", 9f);
    this.hleForgetPassword.Properties.Appearance.Options.UseBackColor = true;
    this.hleForgetPassword.Properties.Appearance.Options.UseFont = true;
    this.hleForgetPassword.Properties.Appearance.Options.UseTextOptions = true;
    this.hleForgetPassword.Properties.Appearance.TextOptions.HAlignment = HorzAlignment.Far;
    this.hleForgetPassword.Properties.BorderStyle = BorderStyles.NoBorder;
    this.hleForgetPassword.Size = new Size(102, 18);
    this.hleForgetPassword.TabIndex = 1;
    this.AcceptButton = (IButtonControl) this.sbOk;
    this.AutoScaleMode = AutoScaleMode.None;
    this.CancelButton = (IButtonControl) this.sbCancel;
    this.ClientSize = new Size(336, 201);
    this.Controls.Add((Control) this.tableLayoutPanel2);
    this.MaximizeBox = false;
    this.MaximumSize = new Size(352, 240 /*0xF0*/);
    this.MinimizeBox = false;
    this.MinimumSize = new Size(352, 240 /*0xF0*/);
    this.Name = nameof (GetAuthCredentials);
    this.ShowIcon = false;
    this.StartPosition = FormStartPosition.CenterScreen;
    this.Text = ZennoLab_GlobalStringResources.авторизация;
    this.TopMost = true;
    this.teLogin.Properties.EndInit();
    this.tePass.Properties.EndInit();
    this.panel1.ResumeLayout(false);
    this.tableLayoutPanel1.ResumeLayout(false);
    this.tableLayoutPanel2.ResumeLayout(false);
    this.tableLayoutPanel4.ResumeLayout(false);
    this.tableLayoutPanel4.PerformLayout();
    this.pictureEdit2.Properties.EndInit();
    this.tableLayoutPanel3.ResumeLayout(false);
    this.tableLayoutPanel3.PerformLayout();
    this.pictureEdit1.Properties.EndInit();
    this.hleForgetPassword.Properties.EndInit();
    this.ResumeLayout(false);
  }
}
