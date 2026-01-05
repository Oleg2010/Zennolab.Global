// Decompiled with JetBrains decompiler
// Type: Global.SpecialForms.ZennoMessageBoxForm
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.Accessibility;
using DevExpress.LookAndFeel;
using DevExpress.Skins;
using DevExpress.Skins.XtraForm;
using DevExpress.Utils;
using DevExpress.Utils.Drawing;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using Global.Properties;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

#nullable disable
namespace Global.SpecialForms;

public class ZennoMessageBoxForm : DevExpress.XtraEditors.XtraForm
{
  private const int SPACING = 12;
  private ZennoMessageBoxArgs _message;
  private SimpleButton[] _buttons;
  private CheckEdit _doNotShowCheckEdit;
  private Rectangle _iconRectangle;
  private Rectangle _messageRectangle;
  private BaseAccessible _dxAccessible;
  public static bool? ForceShortBox;

  protected internal ZennoMessageBoxArgs Message
  {
    get => this._message;
    set => this._message = value;
  }

  protected internal virtual BaseAccessible DXAccessible
  {
    get
    {
      return this._dxAccessible ?? (this._dxAccessible = (BaseAccessible) new ZennoMessageBoxAccessible(this));
    }
  }

  protected override bool AllowSkinForEmptyText => true;

  public Rectangle MessageRectangle => this._messageRectangle;

  public Rectangle IconRectangle => this._iconRectangle;

  protected virtual bool AllowCustomLookAndFeel => XtraMessageBox.AllowCustomLookAndFeel;

  public ZennoMessageBoxForm()
  {
    this.KeyPreview = true;
    this._message = new ZennoMessageBoxArgs();
  }

  protected internal AccessibleObject GetParentAccessible()
  {
    return base.CreateAccessibilityInstance().Parent;
  }

  protected override AccessibleObject CreateAccessibilityInstance()
  {
    return this.DXAccessible != null ? this.DXAccessible.Accessible : base.CreateAccessibilityInstance();
  }

  protected virtual string GetButtonText(DialogResult target)
  {
    switch (target)
    {
      case DialogResult.OK:
        return Localizer.Active.GetLocalizedString(StringId.XtraMessageBoxOkButtonText);
      case DialogResult.Cancel:
        return Localizer.Active.GetLocalizedString(StringId.XtraMessageBoxCancelButtonText);
      case DialogResult.Abort:
        return Localizer.Active.GetLocalizedString(StringId.XtraMessageBoxAbortButtonText);
      case DialogResult.Retry:
        return Localizer.Active.GetLocalizedString(StringId.XtraMessageBoxRetryButtonText);
      case DialogResult.Ignore:
        return Localizer.Active.GetLocalizedString(StringId.XtraMessageBoxIgnoreButtonText);
      case DialogResult.Yes:
        return Localizer.Active.GetLocalizedString(StringId.XtraMessageBoxYesButtonText);
      case DialogResult.No:
        return Localizer.Active.GetLocalizedString(StringId.XtraMessageBoxNoButtonText);
      default:
        return (string) (ValueType) '&' + target.ToString()?.ToString();
    }
  }

  public DialogResult ShowMessageBoxDialog(ZennoMessageBoxArgs m)
  {
    this._message = m;
    return this.ShowMessageBoxDialog();
  }

  private void CalcIconBounds()
  {
    if (this.Message.Icon != null)
      this._iconRectangle = new Rectangle(12, 12, this.Message.Icon.Width, this.Message.Icon.Height);
    else
      this._iconRectangle = new Rectangle(12, 12, 0, 0);
  }

  private Size GetBordersSizes()
  {
    if (!this.IsCustomPainter)
    {
      Size fixedFrameBorderSize = SystemInformation.FixedFrameBorderSize;
      int width = 2 * fixedFrameBorderSize.Width;
      fixedFrameBorderSize = SystemInformation.FixedFrameBorderSize;
      int height = 2 * fixedFrameBorderSize.Height + SystemInformation.CaptionHeight;
      return new Size(width, height);
    }
    SkinPaddingEdges margins = this.FormPainter.Margins;
    return new Size(margins.Left + margins.Right, margins.Top + margins.Bottom);
  }

  private void CalcMessageBounds()
  {
    int y = 12;
    int x = this.Message.Icon == null ? 12 : this._iconRectangle.Left + this._iconRectangle.Width + 12;
    int width1 = this.MaximumSize.Width;
    Rectangle workingArea;
    if (width1 <= 0)
    {
      workingArea = SystemInformation.WorkingArea;
      width1 = workingArea.Width;
    }
    int maxTextWidth = width1 - this.GetBordersSizes().Width - 12 - x;
    if (maxTextWidth < 10)
      maxTextWidth = 10;
    int height1 = this.MaximumSize.Height;
    if (height1 <= 0)
    {
      workingArea = SystemInformation.WorkingArea;
      height1 = workingArea.Height;
    }
    int maxTextHeight = height1 - 12 - this._buttons[0].Height - 12 - y - this.GetBordersSizes().Height;
    if (maxTextHeight < 10)
      maxTextHeight = 10;
    Size size = this.GuessBestTextSize(this.Message.Text, maxTextWidth, maxTextHeight);
    int width2 = size.Width;
    int height2 = size.Height;
    if (height2 > maxTextHeight)
      height2 = maxTextHeight;
    this._messageRectangle = new Rectangle(x, y, width2, height2);
  }

  private Size GuessBestTextSize(string text, int maxTextWidth, int maxTextHeight)
  {
    int num1 = maxTextWidth / 3;
    GraphicsInfo graphicsInfo = new GraphicsInfo();
    graphicsInfo.AddGraphics((Graphics) null);
    try
    {
      AppearanceObject paintAppearance = this.GetPaintAppearance();
      SizeF sizeF1 = paintAppearance.CalcTextSize(graphicsInfo.Graphics, text, maxTextWidth);
      bool? forceShortBox = XtraMessageBoxForm.ForceShortBox;
      if ((!forceShortBox.GetValueOrDefault() ? 1 : (!forceShortBox.HasValue ? 1 : 0)) != 0 || (double) sizeF1.Width <= (double) num1 || (double) sizeF1.Height >= (double) sizeF1.Width || (double) sizeF1.Height >= (double) maxTextHeight)
        return new Size((int) Math.Ceiling((double) sizeF1.Width), (int) Math.Ceiling((double) sizeF1.Height));
      int width1 = (int) Math.Ceiling((double) sizeF1.Width);
      double num2 = (double) paintAppearance.CalcTextSize(graphicsInfo.Graphics, text, width1).Height;
      int width2 = num1;
      SizeF sizeF2 = paintAppearance.CalcTextSize(graphicsInfo.Graphics, text, width2);
      double a = (double) sizeF2.Height;
      while (num2 != a && (a > (double) maxTextHeight || a >= (double) width2))
      {
        int width3 = (width1 + width2) / 2;
        if (width3 == width2 || width3 == width1)
        {
          width2 = width1;
          a = num2;
          break;
        }
        sizeF2 = paintAppearance.CalcTextSize(graphicsInfo.Graphics, text, width3);
        double height = (double) sizeF2.Height;
        if (height <= (double) maxTextHeight && height < (double) width3)
        {
          width1 = width3;
          num2 = height;
        }
        else
        {
          width2 = width3;
          a = height;
        }
      }
      int width4 = width2 / 3 * 2;
      sizeF2 = paintAppearance.CalcTextSize(graphicsInfo.Graphics, text, width4);
      if ((double) sizeF2.Height >= a)
      {
        while (true)
        {
          int width5 = (width4 + width2) / 2;
          if (width5 != width4 && width5 != width2)
          {
            sizeF2 = paintAppearance.CalcTextSize(graphicsInfo.Graphics, text, width5);
            double height = (double) sizeF2.Height;
            if (height <= a)
            {
              width2 = width5;
              a = height;
            }
            else
              width4 = width5;
          }
          else
            break;
        }
      }
      return new Size(width2, (int) Math.Ceiling(a));
    }
    finally
    {
      graphicsInfo.ReleaseGraphics();
    }
  }

  private void CreateCheckBox()
  {
    if (string.IsNullOrEmpty(this.Message.DoNotShow))
      return;
    this._doNotShowCheckEdit = new CheckEdit();
    this._doNotShowCheckEdit.LookAndFeel.Assign((UserLookAndFeel) this.LookAndFeel);
    string[] strArray = this.Message.DoNotShow.Split('.');
    this._doNotShowCheckEdit.Checked = GlobalSettings.Settings.ReadSetting<bool>(strArray[0], strArray[1], strArray[2], (object) false);
    this._doNotShowCheckEdit.Text = ZennoLab_GlobalStringResources.не_показывать_снова;
    this._doNotShowCheckEdit.Width = 300;
    this._doNotShowCheckEdit.CheckedChanged += new EventHandler(this.DoNotShowCheckEditCheckedChanged);
    this.Controls.Add((Control) this._doNotShowCheckEdit);
  }

  private void DoNotShowCheckEditCheckedChanged(object sender, EventArgs e)
  {
    string[] strArray = this.Message.DoNotShow.Split('.');
    GlobalSettings.Settings.WriteSetting(strArray[0], strArray[1], strArray[2], (object) this._doNotShowCheckEdit.Checked);
  }

  private void CreateButtons()
  {
    if (this.Message.Buttons == null || this.Message.Buttons.Length == 0)
      throw new ArgumentException("At least one button must be specified", "buttons");
    this._buttons = new SimpleButton[this.Message.Buttons.Length];
    int num = 0;
    for (int index1 = 0; index1 < this._buttons.Length; ++index1)
    {
      int index2 = (this.Message.DefaultButtonIndex + index1) % this._buttons.Length;
      SimpleButton simpleButton = new SimpleButton();
      simpleButton.LookAndFeel.Assign((UserLookAndFeel) this.LookAndFeel);
      this._buttons[index2] = simpleButton;
      simpleButton.DialogResult = this.Message.Buttons[index2];
      if (simpleButton.DialogResult == DialogResult.None)
        throw new ArgumentException("The 'DialogResult.None' button cannot be specified", "buttons");
      if (simpleButton.DialogResult == DialogResult.Cancel)
        this.CancelButton = (IButtonControl) simpleButton;
      simpleButton.Text = this.GetButtonText(simpleButton.DialogResult);
      Size size = simpleButton.CalcBestSize();
      if (size.Width > simpleButton.Width)
        simpleButton.Width = size.Width;
      if (size.Height > num && size.Height > simpleButton.Height)
        num = size.Height;
      this.Controls.Add((Control) simpleButton);
    }
    if (num > 0)
    {
      foreach (Control button in this._buttons)
        button.Height = num;
    }
    if (this._buttons.Length == 1)
      this.CancelButton = (IButtonControl) this._buttons[0];
    if (this.CancelButton != null)
      return;
    this.ControlBox = false;
  }

  private Font GetCaptionFont()
  {
    return this.IsCustomPainter ? (Font) new AppearanceObject(this.FormPainter.GetDefaultAppearance()).Font.Clone() : ControlUtils.GetCaptionFont();
  }

  private int GetCloseButtonWidth()
  {
    return this.IsCustomPainter ? new FormCaptionButtonSkinPainter((ISkinProvider) this.FormPainter).CalcObjectMinBounds((ObjectInfoArgs) new FormCaptionButton(FormCaptionButtonKind.Close)).Width : SystemInformation.CaptionButtonSize.Width;
  }

  private void CalcFinalSizes()
  {
    int num1 = 0;
    foreach (SimpleButton button in this._buttons)
    {
      if (num1 != 0)
        num1 += 12;
      num1 += button.Width;
    }
    int y = this._messageRectangle.Bottom + 12;
    if (this.Message.Icon != null && this._iconRectangle.Bottom + 12 > y)
      y = this._iconRectangle.Bottom + 12;
    int num2 = this.MinimumSize.Width;
    if (num2 == 0)
      num2 = SystemInformation.MinimumWindowSize.Width;
    if (num2 < this._messageRectangle.Right + 12)
      num2 = this._messageRectangle.Right + 12;
    if (num2 < num1 + 12 + 12)
      num2 = num1 + 12 + 12;
    GraphicsInfo graphicsInfo = new GraphicsInfo();
    graphicsInfo.AddGraphics((Graphics) null);
    try
    {
      using (StringFormat strFormat = TextOptions.DefaultStringFormat.Clone() as StringFormat)
      {
        strFormat.FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
        using (Font captionFont = this.GetCaptionFont())
        {
          int num3 = (int) Math.Ceiling((double) graphicsInfo.Cache.CalcTextSize(this.Text, captionFont, strFormat, 0).Width) + this.GetBordersSizes().Width;
          if (this.ControlBox)
            num3 += this.GetCloseButtonWidth();
          int num4 = Math.Min(SystemInformation.WorkingArea.Width / 3 * 2, num3 + 2);
          if (num2 < num4)
            num2 = num4;
        }
      }
    }
    finally
    {
      graphicsInfo.ReleaseGraphics();
    }
    this.Width = num2 + this.GetBordersSizes().Width;
    int num5 = y + this._buttons[0].Height + 12 + this.GetBordersSizes().Height;
    int num6 = 0;
    if (this._doNotShowCheckEdit != null)
    {
      Padding margin = this._doNotShowCheckEdit.Margin;
      num6 = this._doNotShowCheckEdit.Height + margin.Top + margin.Bottom;
      num5 += num6;
      this._doNotShowCheckEdit.Location = new Point(12, y);
    }
    this.Height = num5;
    int x = (num2 - num1) / 2;
    for (int index = 0; index < this._buttons.Length; ++index)
    {
      this._buttons[index].Location = new Point(x, y + num6);
      x += this._buttons[index].Width + 12;
    }
    if (this.Message.Icon == null)
      this._messageRectangle.Offset((num2 - (this._messageRectangle.Right + 12)) / 2, 0);
    if (this.Message.Icon == null || this._messageRectangle.Height >= this._iconRectangle.Height)
      return;
    this._messageRectangle.Offset(0, (this._iconRectangle.Height - this._messageRectangle.Height) / 2);
  }

  private DialogResult ShowMessageBoxDialog()
  {
    if (this.Message.GetLookAndFeel() != null)
      this.LookAndFeel.Assign(this.Message.GetLookAndFeel());
    if (!this.AllowCustomLookAndFeel && this.LookAndFeel.ActiveStyle != ActiveLookAndFeelStyle.Skin)
    {
      if (UserLookAndFeel.Default.ActiveStyle == ActiveLookAndFeelStyle.Office2003)
        this.LookAndFeel.SetStyle(LookAndFeelStyle.Office2003, true, false, "");
      else
        this.LookAndFeel.SetDefaultStyle();
    }
    this.Text = this.Message.Caption;
    this.FormBorderStyle = FormBorderStyle.FixedDialog;
    this.MinimizeBox = false;
    this.MaximizeBox = false;
    IWin32Window owner = this.Message.Owner;
    if (owner == null)
    {
      Form activeForm = Form.ActiveForm;
      if (activeForm != null && !activeForm.InvokeRequired)
        owner = (IWin32Window) activeForm;
    }
    if (owner != null && owner is Control control)
    {
      if (!control.Visible)
      {
        owner = (IWin32Window) null;
      }
      else
      {
        Form form = control.FindForm();
        if (form != null && (!form.Visible || form.WindowState == FormWindowState.Minimized))
          owner = (IWin32Window) null;
      }
    }
    if (owner == null)
    {
      this.ShowInTaskbar = true;
      this.StartPosition = FormStartPosition.CenterScreen;
    }
    else
    {
      this.ShowInTaskbar = false;
      this.StartPosition = FormStartPosition.CenterParent;
    }
    this.CreateButtons();
    this.CreateCheckBox();
    this.CalcIconBounds();
    this.CalcMessageBounds();
    this.CalcFinalSizes();
    if (owner is Form form1 && form1.TopMost)
      this.TopMost = true;
    return this.DoShowDialog(owner);
  }

  protected virtual DialogResult DoShowDialog(IWin32Window owner)
  {
    DialogResult dialogResult = this.ShowDialog(owner);
    this.Dispose();
    return Array.IndexOf<DialogResult>(this.Message.Buttons, dialogResult) == -1 ? this.Message.Buttons[0] : dialogResult;
  }

  private AppearanceObject GetPaintAppearance()
  {
    return new AppearanceObject(this.Appearance, this.DefaultAppearance)
    {
      TextOptions = {
        WordWrap = WordWrap.Wrap,
        VAlignment = VertAlignment.Top,
        Trimming = Trimming.EllipsisCharacter
      }
    };
  }

  protected override void OnPaint(PaintEventArgs e)
  {
    base.OnPaint(e);
    using (GraphicsCache cache = new GraphicsCache(e))
    {
      if (this.Message.Icon != null)
        cache.Graphics.DrawIcon(this.Message.Icon, this._iconRectangle);
      this.GetPaintAppearance().DrawString(cache, this.Message.Text, this._messageRectangle);
    }
  }

  protected override void OnClosing(CancelEventArgs e)
  {
    if (this.CancelButton == null && this.DialogResult == DialogResult.Cancel)
      e.Cancel = true;
    base.OnClosing(e);
  }

  protected override void OnKeyPress(KeyPressEventArgs e)
  {
    if (e.KeyChar != '\u0003')
      return;
    e.Handled = true;
    try
    {
      Clipboard.SetDataObject((object) (this._message.Caption + Environment.NewLine + Environment.NewLine + this._message.Text), true);
    }
    catch (Exception ex)
    {
    }
  }

  protected override void OnVisibleChanged(EventArgs e)
  {
    base.OnVisibleChanged(e);
    if (!this.Visible || this.ContainsFocus)
      return;
    this.Activate();
  }
}
