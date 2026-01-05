// Decompiled with JetBrains decompiler
// Type: Global.SpecialForms.ZennoMessageBoxArgs
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using System.Drawing;
using System.Windows.Forms;

#nullable disable
namespace Global.SpecialForms;

public class ZennoMessageBoxArgs
{
  public UserLookAndFeel LookAndFeel { get; set; }

  public Icon Icon { get; set; }

  public string Caption { get; set; }

  public string Text { get; set; }

  public int DefaultButtonIndex { get; set; }

  public IWin32Window Owner { get; set; }

  public DialogResult[] Buttons { get; set; }

  public string DoNotShow { get; set; }

  public ZennoMessageBoxArgs()
    : this((IWin32Window) null, string.Empty, string.Empty, new DialogResult[0], (Icon) null, 0)
  {
  }

  public ZennoMessageBoxArgs(
    IWin32Window owner,
    string text,
    string caption,
    DialogResult[] buttons,
    Icon icon,
    int defaultButtonIndex)
    : this((UserLookAndFeel) null, owner, text, caption, buttons, icon, defaultButtonIndex)
  {
  }

  public ZennoMessageBoxArgs(
    UserLookAndFeel lookAndFeel,
    IWin32Window owner,
    string text,
    string caption,
    DialogResult[] buttons,
    Icon icon,
    int defaultButtonIndex,
    string doNotShow = null)
  {
    this.LookAndFeel = lookAndFeel;
    this.Owner = owner;
    this.Text = text;
    this.Caption = caption;
    this.Buttons = buttons;
    this.Icon = icon;
    this.DefaultButtonIndex = defaultButtonIndex;
    this.DoNotShow = doNotShow;
  }

  public UserLookAndFeel GetLookAndFeel()
  {
    if (this.LookAndFeel != null)
      return this.LookAndFeel;
    return this.Owner is XtraForm owner ? (UserLookAndFeel) owner.LookAndFeel : (UserLookAndFeel) null;
  }
}
