// Decompiled with JetBrains decompiler
// Type: Global.HotKeys.HotKeyAction
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.XtraBars;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

#nullable disable
namespace Global.HotKeys;

public class HotKeyAction
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();

  public Keys[] KeyCombination { get; set; }

  public bool CtrlPressed { get; set; }

  public bool ShiftPressed { get; set; }

  public bool AltPressed { get; set; }

  public string Caption { get; set; }

  public string Description { get; set; }

  public List<BarItem> Controls { get; set; }

  public string Tag { get; set; }

  public string DefaultHotKey { get; set; }

  public event EventHandler<HotKeyChangedEventArgs> HotKeyChanged;

  protected virtual void OnHotKeyChanged(HotKeyChangedEventArgs e)
  {
    EventHandler<HotKeyChangedEventArgs> hotKeyChanged = this.HotKeyChanged;
    if (hotKeyChanged == null)
      return;
    hotKeyChanged((object) this, e);
  }

  public HotKeyAction()
  {
    this.Caption = "";
    this.Description = "";
    this.Tag = "";
    this.Controls = new List<BarItem>();
  }

  public BarShortcut ToShortcut() => HotKeyAction.CreateShortcut(this);

  public bool IsDefaultHotKey()
  {
    HotKeyAction action = new HotKeyAction();
    action.FromString(this.DefaultHotKey);
    return this.EqualsKeys(action);
  }

  public bool EqualsKeys(HotKeyAction action)
  {
    return action != null && HotKeyAction.EqualsKeys(this, action);
  }

  public void FromString(string input)
  {
    try
    {
      HotKeyChangedEventArgs e = new HotKeyChangedEventArgs()
      {
        Action = this
      };
      string[] strArray = input.Split(new string[1]{ "+" }, StringSplitOptions.RemoveEmptyEntries);
      this.ShiftPressed = this.CtrlPressed = this.AltPressed = false;
      List<Keys> keysList = new List<Keys>();
      for (int index = 0; index < strArray.Length; ++index)
      {
        string s = strArray[index].Trim();
        if ("Ctrl".Equals(s, StringComparison.InvariantCultureIgnoreCase))
          s = "Control";
        if (int.TryParse(s, out int _))
          s = "D" + s;
        Keys result;
        if (!Enum.TryParse<Keys>(s, true, out result))
        {
          HotKeyAction._log.Debug("Error in HotKeyAction.FromString: {0}", input);
          return;
        }
        switch (result)
        {
          case Keys.ShiftKey:
          case Keys.LShiftKey:
          case Keys.RShiftKey:
          case Keys.Shift:
            this.ShiftPressed = true;
            break;
          case Keys.ControlKey:
          case Keys.LControlKey:
          case Keys.RControlKey:
          case Keys.Control:
            this.CtrlPressed = true;
            break;
          case Keys.Alt:
            this.AltPressed = true;
            break;
          default:
            keysList.Add(result);
            break;
        }
      }
      this.KeyCombination = keysList.ToArray();
      this.OnHotKeyChanged(e);
    }
    catch (Exception ex)
    {
      HotKeyAction._log.Debug(ex, "Error in HotKeyAction.FromString");
    }
  }

  public override string ToString()
  {
    return (this.CtrlPressed ? "Ctrl + " : "") + (this.ShiftPressed ? "Shift + " : "") + (this.AltPressed ? "Alt + " : "") + (this.KeyCombination == null || !((IEnumerable<Keys>) this.KeyCombination).Any<Keys>() ? "" : string.Join<Keys>(string.Format("{0}+{0}", (object) " "), (IEnumerable<Keys>) this.KeyCombination));
  }

  public override bool Equals(object obj)
  {
    if (!(obj is HotKeyAction))
      return false;
    if (!string.IsNullOrEmpty(this.Tag))
      return this.Tag.Equals(((HotKeyAction) obj).Tag);
    return HotKeyAction.EqualsKeys(this, (HotKeyAction) obj) && !this.Controls.Where<BarItem>((Func<BarItem, int, bool>) ((t, i) => t != ((HotKeyAction) obj).Controls[i])).Any<BarItem>() && this.Caption == ((HotKeyAction) obj).Caption && this.Description == ((HotKeyAction) obj).Description;
  }

  protected bool Equals(HotKeyAction other)
  {
    return object.Equals((object) this.KeyCombination, (object) other.KeyCombination);
  }

  private static bool EqualsKeys(HotKeyAction first, HotKeyAction second)
  {
    return first != null && second != null && first.KeyCombination != null && second.KeyCombination != null && first.KeyCombination.Length == second.KeyCombination.Length && first.AltPressed == second.AltPressed && first.CtrlPressed == second.CtrlPressed && first.ShiftPressed == second.ShiftPressed && !((IEnumerable<Keys>) first.KeyCombination).Where<Keys>((Func<Keys, int, bool>) ((t, i) => t != second.KeyCombination[i])).Any<Keys>();
  }

  private static BarShortcut CreateShortcut(HotKeyAction action)
  {
    try
    {
      if (action == null)
        return new BarShortcut();
      Keys keys = Keys.None;
      if (action.AltPressed)
        keys |= Keys.Alt;
      if (action.CtrlPressed)
        keys |= Keys.Control;
      if (action.ShiftPressed)
        keys |= Keys.Shift;
      if (action.KeyCombination != null && ((IEnumerable<Keys>) action.KeyCombination).Any<Keys>())
        keys = ((IEnumerable<Keys>) action.KeyCombination).Aggregate<Keys, Keys>(keys, (Func<Keys, Keys, Keys>) ((current, key) => current | key));
      return new BarShortcut(keys);
    }
    catch (Exception ex)
    {
      HotKeyAction._log.Debug(ex, "Error in HotKeyAction.CreateShortcut");
    }
    return new BarShortcut();
  }
}
