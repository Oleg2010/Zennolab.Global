// Decompiled with JetBrains decompiler
// Type: Global.SpecialForms.ZennoMessageBox
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using Global.Properties;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

#nullable disable
namespace Global.SpecialForms;

public static class ZennoMessageBox
{
  private const string DEFAULT_CAPTION = "";
  private const IWin32Window DEFAULT_OWNER = null;
  private const MessageBoxButtons DEFAULT_BUTTONS = MessageBoxButtons.OK;
  private const MessageBoxIcon DEFAULT_ICON = MessageBoxIcon.None;
  private const MessageBoxDefaultButton DEFAULT_DEF_BUTTON = MessageBoxDefaultButton.Button1;
  private static bool _allowCustomLookAndFeel;

  public static bool AllowCustomLookAndFeel
  {
    get => ZennoMessageBox._allowCustomLookAndFeel;
    set => ZennoMessageBox._allowCustomLookAndFeel = value;
  }

  public static DialogResult Show(string text)
  {
    return ZennoMessageBox.Show((IWin32Window) null, text, "", MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
  }

  public static DialogResult Show(IWin32Window owner, string text)
  {
    return ZennoMessageBox.Show(owner, text, "", MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
  }

  public static DialogResult Show(string text, string caption)
  {
    return ZennoMessageBox.Show((IWin32Window) null, text, caption, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
  }

  public static DialogResult Show(IWin32Window owner, string text, string caption)
  {
    return ZennoMessageBox.Show(owner, text, caption, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
  }

  public static DialogResult Show(string text, string caption, MessageBoxButtons buttons)
  {
    return ZennoMessageBox.Show((IWin32Window) null, text, caption, buttons, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
  }

  public static DialogResult Show(
    IWin32Window owner,
    string text,
    string caption,
    MessageBoxButtons buttons)
  {
    return ZennoMessageBox.Show(owner, text, caption, buttons, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
  }

  public static DialogResult Show(
    string text,
    string caption,
    MessageBoxButtons buttons,
    MessageBoxIcon icon)
  {
    return ZennoMessageBox.Show((IWin32Window) null, text, caption, buttons, icon, MessageBoxDefaultButton.Button1);
  }

  public static DialogResult Show(
    IWin32Window owner,
    string text,
    string caption,
    MessageBoxButtons buttons,
    MessageBoxIcon icon)
  {
    return ZennoMessageBox.Show(owner, text, caption, buttons, icon, MessageBoxDefaultButton.Button1);
  }

  public static DialogResult Show(
    string text,
    string caption,
    MessageBoxButtons buttons,
    MessageBoxIcon icon,
    MessageBoxDefaultButton defaultButton)
  {
    return ZennoMessageBox.Show((IWin32Window) null, text, caption, buttons, icon, defaultButton);
  }

  public static DialogResult Show(
    string text,
    string caption,
    MessageBoxButtons buttons,
    MessageBoxIcon icon,
    MessageBoxDefaultButton defaultButton,
    string doNotShowSetting)
  {
    return ZennoMessageBox.Show((IWin32Window) null, text, caption, buttons, icon, defaultButton, doNotShowSetting);
  }

  public static DialogResult Show(
    IWin32Window owner,
    string text,
    string caption,
    MessageBoxButtons buttons,
    MessageBoxIcon icon,
    MessageBoxDefaultButton defaultButton,
    string doNotShowSettings = null)
  {
    return ZennoMessageBox.Show(owner, text, caption, ZennoMessageBox.MessageBoxButtonsToDialogResults(buttons), ZennoMessageBox.MessageBoxIconToIcon(icon), ZennoMessageBox.MessageBoxDefaultButtonToInt(defaultButton), icon, doNotShowSettings);
  }

  public static DialogResult Show(UserLookAndFeel lookAndFeel, string text)
  {
    return ZennoMessageBox.Show(lookAndFeel, (IWin32Window) null, text, "", MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
  }

  public static DialogResult Show(UserLookAndFeel lookAndFeel, IWin32Window owner, string text)
  {
    return ZennoMessageBox.Show(lookAndFeel, owner, text, "", MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
  }

  public static DialogResult Show(UserLookAndFeel lookAndFeel, string text, string caption)
  {
    return ZennoMessageBox.Show(lookAndFeel, (IWin32Window) null, text, caption, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
  }

  public static DialogResult Show(
    UserLookAndFeel lookAndFeel,
    IWin32Window owner,
    string text,
    string caption)
  {
    return ZennoMessageBox.Show(lookAndFeel, owner, text, caption, MessageBoxButtons.OK, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
  }

  public static DialogResult Show(
    UserLookAndFeel lookAndFeel,
    string text,
    string caption,
    MessageBoxButtons buttons)
  {
    return ZennoMessageBox.Show(lookAndFeel, (IWin32Window) null, text, caption, buttons, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
  }

  public static DialogResult Show(
    UserLookAndFeel lookAndFeel,
    IWin32Window owner,
    string text,
    string caption,
    MessageBoxButtons buttons)
  {
    return ZennoMessageBox.Show(lookAndFeel, owner, text, caption, buttons, MessageBoxIcon.None, MessageBoxDefaultButton.Button1);
  }

  public static DialogResult Show(
    UserLookAndFeel lookAndFeel,
    string text,
    string caption,
    MessageBoxButtons buttons,
    MessageBoxIcon icon)
  {
    return ZennoMessageBox.Show(lookAndFeel, (IWin32Window) null, text, caption, buttons, icon, MessageBoxDefaultButton.Button1);
  }

  public static DialogResult Show(
    UserLookAndFeel lookAndFeel,
    IWin32Window owner,
    string text,
    string caption,
    MessageBoxButtons buttons,
    MessageBoxIcon icon)
  {
    return ZennoMessageBox.Show(lookAndFeel, owner, text, caption, buttons, icon, MessageBoxDefaultButton.Button1);
  }

  public static DialogResult Show(
    UserLookAndFeel lookAndFeel,
    string text,
    string caption,
    MessageBoxButtons buttons,
    MessageBoxIcon icon,
    MessageBoxDefaultButton defaultButton)
  {
    return ZennoMessageBox.Show(lookAndFeel, (IWin32Window) null, text, caption, buttons, icon, defaultButton);
  }

  public static DialogResult Show(
    UserLookAndFeel lookAndFeel,
    IWin32Window owner,
    string text,
    string caption,
    MessageBoxButtons buttons,
    MessageBoxIcon icon,
    MessageBoxDefaultButton defaultButton)
  {
    return ZennoMessageBox.Show(lookAndFeel, owner, text, caption, ZennoMessageBox.MessageBoxButtonsToDialogResults(buttons), ZennoMessageBox.MessageBoxIconToIcon(icon), ZennoMessageBox.MessageBoxDefaultButtonToInt(defaultButton), icon);
  }

  private static DialogResult[] MessageBoxButtonsToDialogResults(MessageBoxButtons buttons)
  {
    if (!Enum.IsDefined(typeof (MessageBoxButtons), (object) buttons))
      throw new InvalidEnumArgumentException(nameof (buttons), (int) buttons, typeof (DialogResult));
    switch (buttons)
    {
      case MessageBoxButtons.OK:
        return new DialogResult[1]{ DialogResult.OK };
      case MessageBoxButtons.OKCancel:
        return new DialogResult[2]
        {
          DialogResult.OK,
          DialogResult.Cancel
        };
      case MessageBoxButtons.AbortRetryIgnore:
        return new DialogResult[3]
        {
          DialogResult.Abort,
          DialogResult.Retry,
          DialogResult.Ignore
        };
      case MessageBoxButtons.YesNoCancel:
        return new DialogResult[3]
        {
          DialogResult.Yes,
          DialogResult.No,
          DialogResult.Cancel
        };
      case MessageBoxButtons.YesNo:
        return new DialogResult[2]
        {
          DialogResult.Yes,
          DialogResult.No
        };
      case MessageBoxButtons.RetryCancel:
        return new DialogResult[2]
        {
          DialogResult.Retry,
          DialogResult.Cancel
        };
      default:
        throw new ArgumentException(nameof (buttons));
    }
  }

  private static Icon MessageBoxIconToIcon(MessageBoxIcon icon)
  {
    if (!Enum.IsDefined(typeof (MessageBoxIcon), (object) icon))
      throw new InvalidEnumArgumentException(nameof (icon), (int) icon, typeof (DialogResult));
    switch (icon)
    {
      case MessageBoxIcon.None:
        return (Icon) null;
      case MessageBoxIcon.Hand:
        return XtraMessageBox.MessageBoxIconToIcon(MessageBoxIcon.Hand);
      case MessageBoxIcon.Question:
      case MessageBoxIcon.Exclamation:
        return XtraMessageBox.MessageBoxIconToIcon(icon);
      case MessageBoxIcon.Asterisk:
        return Resources.XtraMessageBoxInfo;
      default:
        throw new ArgumentException(nameof (icon));
    }
  }

  private static int MessageBoxDefaultButtonToInt(MessageBoxDefaultButton defButton)
  {
    if (!Enum.IsDefined(typeof (MessageBoxDefaultButton), (object) defButton))
      throw new InvalidEnumArgumentException(nameof (defButton), (int) defButton, typeof (DialogResult));
    if (defButton == MessageBoxDefaultButton.Button1)
      return 0;
    if (defButton == MessageBoxDefaultButton.Button2)
      return 1;
    if (defButton == MessageBoxDefaultButton.Button3)
      return 2;
    throw new ArgumentException("defaultButton");
  }

  public static DialogResult Show(
    UserLookAndFeel lookAndFeel,
    IWin32Window owner,
    string text,
    string caption,
    DialogResult[] buttons,
    Icon icon,
    int defaultButton,
    MessageBoxIcon messageBeepSound,
    string doNotShowSetting = null)
  {
    if (!string.IsNullOrEmpty(doNotShowSetting))
    {
      string[] strArray = doNotShowSetting.Split('.');
      if (strArray.Length != 3)
        throw new ArgumentException("DoNotShowSetting should have format [0].[1].[2]", nameof (doNotShowSetting));
      if (GlobalSettings.Settings.ReadSetting<bool>(strArray[0], strArray[1], strArray[2], (object) false))
        return DialogResult.Cancel;
    }
    ZennoMessageBox.MessageBeep((int) messageBeepSound);
    return new ZennoMessageBoxForm().ShowMessageBoxDialog(new ZennoMessageBoxArgs(lookAndFeel, owner, text, caption, buttons, icon, defaultButton, doNotShowSetting));
  }

  public static DialogResult Show(
    IWin32Window owner,
    string text,
    string caption,
    DialogResult[] buttons,
    Icon icon,
    int defaultButton,
    MessageBoxIcon messageBeepSound,
    string doNotShowSetting = null)
  {
    if (!string.IsNullOrEmpty(doNotShowSetting))
    {
      string[] strArray = doNotShowSetting.Split('.');
      if (strArray.Length != 3)
        throw new ArgumentException("DoNotShowSetting should have format [0].[1].[2]", nameof (doNotShowSetting));
      if (GlobalSettings.Settings.ReadSetting<bool>(strArray[0], strArray[1], strArray[2], (object) false))
        return DialogResult.Cancel;
    }
    return ZennoMessageBox.Show((UserLookAndFeel) null, owner, text, caption, buttons, icon, defaultButton, messageBeepSound, doNotShowSetting);
  }

  [DllImport("user32.dll")]
  private static extern bool MessageBeep(int uType);
}
