// Decompiled with JetBrains decompiler
// Type: Global.MessageBoxLoader
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.XtraEditors;
using System.Windows.Forms;

#nullable disable
namespace Global;

public static class MessageBoxLoader
{
  public static DialogResult ShowXtraMessageBox(
    IWin32Window parent,
    string text,
    string caption,
    MessageBoxButtons buttons,
    MessageBoxIcon icon)
  {
    return XtraMessageBox.Show(parent, text, caption, buttons, icon);
  }

  public static DialogResult ShowXtraMessageBox(
    string text,
    string caption,
    MessageBoxButtons buttons,
    MessageBoxIcon icon)
  {
    return XtraMessageBox.Show(text, caption, buttons, icon);
  }
}
