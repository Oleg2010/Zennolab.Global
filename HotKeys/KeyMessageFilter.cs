// Decompiled with JetBrains decompiler
// Type: Global.HotKeys.KeyMessageFilter
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Windows.Input;

#nullable disable
namespace Global.HotKeys;

public class KeyMessageFilter : IMessageFilter
{
  private const int WM_KEYDOWN = 256 /*0x0100*/;
  private const int WM_KEYUP = 257;
  private const int WM_SYSKEYDOWN = 260;
  private const int WM_SYSKEYUP = 261;
  private readonly List<Key> _modifierList = new List<Key>();
  private readonly List<Key> _keyList = new List<Key>();
  private readonly List<Key> _allKeyList = new List<Key>();

  public List<Key> ModifierKeys => this._modifierList;

  public List<Key> PressedKeys => this._keyList;

  public List<Key> AllPressedKeys => this._allKeyList;

  public event EventHandler<AllKeyListChangedEventArgs> AllKeyListChanged;

  public bool PreFilterMessage(ref Message m)
  {
    try
    {
      if ((long) m.WParam >= (long) int.MaxValue || (long) m.WParam <= (long) int.MinValue)
        return false;
      Key key = KeyInterop.KeyFromVirtualKey((int) m.WParam);
      bool flag = false;
      if (m.Msg == 256 /*0x0100*/ || m.Msg == 260)
      {
        if (key == Key.Space)
          Variables.IsSpaceKeyPressed = true;
        if (key == Key.LeftCtrl || key == Key.RightCtrl)
          Variables.IsControlKeyPressed = true;
        if (!this._allKeyList.Contains(key))
        {
          this._allKeyList.Add(key);
          flag = true;
        }
        if (key != Key.LeftShift && key != Key.RightShift && key != Key.LeftCtrl && key != Key.RightCtrl && key != Key.LeftAlt && key != Key.RightAlt)
        {
          if (!this._keyList.Contains(key))
            this._keyList.Add(key);
        }
        else if (!this._modifierList.Contains(key))
          this._modifierList.Add(key);
      }
      if (m.Msg == 257 || m.Msg == 261)
      {
        if (key == Key.Space)
          Variables.IsSpaceKeyPressed = false;
        if (key == Key.LeftCtrl || key == Key.RightCtrl)
          Variables.IsControlKeyPressed = false;
        this._allKeyList.Remove(key);
        flag = true;
        if (key != Key.LeftShift && key != Key.RightShift && key != Key.LeftCtrl && key != Key.RightCtrl && key != Key.LeftAlt && key != Key.RightAlt)
          this._keyList.Remove(key);
        else
          this._modifierList.Remove(key);
      }
      if (flag)
      {
        if (this.OnAllKeyListChanged())
          return true;
      }
    }
    catch (Exception ex)
    {
    }
    return false;
  }

  protected virtual bool OnAllKeyListChanged()
  {
    AllKeyListChangedEventArgs e = new AllKeyListChangedEventArgs();
    EventHandler<AllKeyListChangedEventArgs> allKeyListChanged = this.AllKeyListChanged;
    if (allKeyListChanged != null)
      allKeyListChanged((object) this, e);
    return e.Handled;
  }
}
