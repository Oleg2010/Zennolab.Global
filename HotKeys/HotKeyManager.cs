// Decompiled with JetBrains decompiler
// Type: Global.HotKeys.HotKeyManager
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using NLog;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Input;
using System.Xml;

#nullable disable
namespace Global.HotKeys;

public class HotKeyManager : IEnumerable<HotKeyAction>, IEnumerable
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  private readonly List<HotKeyAction> _actions = new List<HotKeyAction>();
  private readonly KeyMessageFilter _messageFilter = new KeyMessageFilter();
  private readonly object _syncObj = new object();
  private static readonly Lazy<HotKeyManager> _instance = new Lazy<HotKeyManager>((Func<HotKeyManager>) (() => new HotKeyManager()));

  protected HotKeyManager() => Application.AddMessageFilter((IMessageFilter) this._messageFilter);

  public static HotKeyManager Instance => HotKeyManager._instance.Value;

  public event EventHandler<HotKeysAddedEventArgs> ControlScanned;

  protected virtual void OnControlScanned(List<HotKeyAction> newActions)
  {
    EventHandler<HotKeysAddedEventArgs> controlScanned = this.ControlScanned;
    if (controlScanned == null)
      return;
    controlScanned((object) this, new HotKeysAddedEventArgs(newActions));
  }

  public event EventHandler<HotKeysResetEventArgs> HotKeysResetToDefault;

  protected virtual void OnHotKeysResetToDefault(HotKeysResetEventArgs e)
  {
    EventHandler<HotKeysResetEventArgs> keysResetToDefault = this.HotKeysResetToDefault;
    if (keysResetToDefault == null)
      return;
    keysResetToDefault((object) this, e);
  }

  public event EventHandler<HotKeyChangedEventArgs> HotKeyChanged;

  protected virtual void OnHotKeyChanged(HotKeyChangedEventArgs e)
  {
    EventHandler<HotKeyChangedEventArgs> hotKeyChanged = this.HotKeyChanged;
    if (hotKeyChanged == null)
      return;
    hotKeyChanged((object) this, e);
  }

  public List<Key> AllPressedKeys => this._messageFilter.AllPressedKeys;

  public List<Key> PressedKeys => this._messageFilter.PressedKeys;

  public List<Key> ModifierKeys => this._messageFilter.ModifierKeys;

  public BarShortcut FindShortcut(BarItem control)
  {
    lock (this._syncObj)
    {
      try
      {
        HotKeyAction hotKeyAction = this._actions.FirstOrDefault<HotKeyAction>((Func<HotKeyAction, bool>) (a => a.Controls.Contains(control)));
        if (hotKeyAction != null)
          return hotKeyAction.ToShortcut();
      }
      catch (Exception ex)
      {
        HotKeyManager._log.Debug(ex, "Error in HotKeyManager.FindShortcut");
      }
      return new BarShortcut();
    }
  }

  public BarShortcut FindShortcut(string tag, BarItem control)
  {
    lock (this._syncObj)
    {
      try
      {
        HotKeyAction hotKeyAction = this._actions.FirstOrDefault<HotKeyAction>((Func<HotKeyAction, bool>) (a => a.Tag.Equals(tag)));
        if (hotKeyAction != null)
        {
          if (!hotKeyAction.Controls.Contains(control))
            hotKeyAction.Controls.Add(control);
          return hotKeyAction.ToShortcut();
        }
      }
      catch (Exception ex)
      {
        HotKeyManager._log.Debug(ex, "Error in HotKeyManager.FindShortcut");
      }
      return new BarShortcut();
    }
  }

  public void DeleteControl(string tag, BarItem control)
  {
    lock (this._syncObj)
    {
      try
      {
        this._actions.FirstOrDefault<HotKeyAction>((Func<HotKeyAction, bool>) (a => a.Tag.Equals(tag)))?.Controls.Remove(control);
      }
      catch (Exception ex)
      {
        HotKeyManager._log.Debug(ex, "Error in HotKeyManager.DeleteControl");
      }
    }
  }

  public int ValidateCombination(string input, out string message)
  {
    message = string.Empty;
    lock (this._syncObj)
    {
      try
      {
        HotKeyAction action = this.ParseString(input);
        HotKeyAction hotKeyAction = this._actions.FirstOrDefault<HotKeyAction>((Func<HotKeyAction, bool>) (a => a.EqualsKeys(action)));
        if (hotKeyAction != null)
        {
          message = hotKeyAction.Caption;
          return 1;
        }
        return action.KeyCombination.Length == 0 ? 2 : 0;
      }
      catch (Exception ex)
      {
        HotKeyManager._log.Debug(ex, "Error in HotKeyManager.ValidateCombination");
      }
      return 4;
    }
  }

  public void ScanControl(BarManager owner) => this.ScanControlInternal(owner.Items);

  public void ScanControl(RibbonControl owner) => this.ScanControlInternal((BarItems) owner.Items);

  public void EnableAllBarItems(object sender, EventArgs args)
  {
    lock (this._syncObj)
    {
      try
      {
        foreach (HotKeyAction action in this._actions)
          action.Controls.ForEach((Action<BarItem>) (c => c.Enabled = true));
      }
      catch (Exception ex)
      {
        HotKeyManager._log.Debug(ex, "Error in HotKeyManager.EnableAllBarItems");
      }
    }
  }

  public void DisableAllBarItems(object sender, EventArgs args)
  {
    lock (this._syncObj)
    {
      try
      {
        foreach (HotKeyAction action in this._actions)
          action.Controls.ForEach((Action<BarItem>) (c => c.Enabled = false));
      }
      catch (Exception ex)
      {
        HotKeyManager._log.Debug(ex, "Error in HotKeyManager.DisableAllBarItems");
      }
    }
  }

  public void SaveSettings(string path)
  {
    lock (this._syncObj)
    {
      try
      {
        XmlDocument xmlDocument = new XmlDocument();
        XmlElement element1 = xmlDocument.CreateElement(nameof (HotKeyManager));
        xmlDocument.AppendChild((XmlNode) element1);
        foreach (HotKeyAction action in this._actions)
        {
          XmlElement element2 = xmlDocument.CreateElement("Action");
          XmlElement element3 = xmlDocument.CreateElement("CurrentHotKey");
          element3.InnerText = action.ToString();
          element2.AppendChild((XmlNode) element3);
          XmlElement element4 = xmlDocument.CreateElement("DefaultHotKey");
          element4.InnerText = action.DefaultHotKey ?? "";
          element2.AppendChild((XmlNode) element4);
          XmlElement element5 = xmlDocument.CreateElement("Tag");
          element5.InnerText = action.Tag ?? "";
          element2.AppendChild((XmlNode) element5);
          element1.AppendChild((XmlNode) element2);
        }
        using (StreamWriter streamWriter = new StreamWriter(path))
          streamWriter.Write(xmlDocument.InnerXml);
      }
      catch (Exception ex)
      {
        HotKeyManager._log.Debug(ex, "Error in HotKeyManager.SaveSettings");
      }
    }
  }

  public void LoadSettings(string path)
  {
    lock (this._syncObj)
    {
      try
      {
        if (string.IsNullOrEmpty(path) || !File.Exists(path))
          return;
        using (StreamReader streamReader = new StreamReader(path))
        {
          string end = streamReader.ReadToEnd();
          XmlDocument xmlDocument = new XmlDocument();
          xmlDocument.LoadXml(end);
          XmlNodeList xmlNodeList = xmlDocument.SelectNodes("HotKeyManager/Action");
          if (xmlNodeList == null)
            return;
          foreach (XmlNode node1 in xmlNodeList)
          {
            try
            {
              string node2 = HotKeyManager.GetNode(node1, "Tag");
              string node3 = HotKeyManager.GetNode(node1, "CurrentHotKey");
              string node4 = HotKeyManager.GetNode(node1, "DefaultHotKey");
              if (!string.IsNullOrEmpty(node2))
                this.AddActionByTag(node3, node2);
              else
                this.AddAction(node3, node4);
            }
            catch (Exception ex)
            {
              HotKeyManager._log.Error(ex, "Error in HotKeyManager.LoadSettings: adding action error");
            }
          }
        }
      }
      catch (Exception ex)
      {
        HotKeyManager._log.Debug(ex, "Error in HotKeyManager.LoadSettings");
      }
    }
  }

  public void AddActionWithTag(string tag, string caption, string description)
  {
    lock (this._syncObj)
    {
      try
      {
        if (string.IsNullOrEmpty(tag))
          return;
        HotKeyAction hotKeyAction = this._actions.FirstOrDefault<HotKeyAction>((Func<HotKeyAction, bool>) (o => o.Tag == tag));
        if (hotKeyAction == null)
        {
          hotKeyAction = new HotKeyAction();
          this._actions.Add(hotKeyAction);
        }
        hotKeyAction.HotKeyChanged += new EventHandler<HotKeyChangedEventArgs>(this.ActionHotKeyChanged);
        hotKeyAction.Description = description;
        hotKeyAction.Caption = caption;
        hotKeyAction.Tag = tag;
        this.OnControlScanned(new List<HotKeyAction>()
        {
          hotKeyAction
        });
      }
      catch (Exception ex)
      {
        HotKeyManager._log.Debug(ex, "Error in AddActionWithTag");
      }
    }
  }

  public void SetToDefault()
  {
    lock (this._syncObj)
    {
      try
      {
        List<string> oldHotKeys = new List<string>();
        List<string> newHotKeys = new List<string>();
        foreach (HotKeyAction action in this._actions)
        {
          oldHotKeys.Add(action.ToString());
          action.FromString(action.DefaultHotKey ?? "");
          newHotKeys.Add(action.ToString());
        }
        this.OnHotKeysResetToDefault(new HotKeysResetEventArgs(oldHotKeys, newHotKeys));
        oldHotKeys.Clear();
        newHotKeys.Clear();
      }
      catch (Exception ex)
      {
        HotKeyManager._log.Debug(ex, "Error in HotKeyManager.SetToDefault");
      }
    }
  }

  public void Reinit()
  {
    List<HotKeyAction> list;
    lock (this._syncObj)
      list = this._actions.ToList<HotKeyAction>();
    this.OnControlScanned(list);
  }

  public void Apply()
  {
    lock (this._syncObj)
    {
      foreach (HotKeyAction hotKeyAction in this._actions.Where<HotKeyAction>((Func<HotKeyAction, bool>) (w => w.Controls.Any<BarItem>())))
      {
        BarShortcut shortcut = hotKeyAction.ToShortcut();
        foreach (BarItem control in hotKeyAction.Controls)
        {
          if (control.ItemShortcut != shortcut)
            control.ItemShortcut = shortcut;
        }
      }
    }
  }

  private HotKeyAction CompleteAction(BarItem item)
  {
    lock (this._syncObj)
    {
      try
      {
        if (item == null)
          return (HotKeyAction) null;
        HotKeyAction hotKeyAction = this._actions.FirstOrDefault<HotKeyAction>((Func<HotKeyAction, bool>) (o => o.DefaultHotKey == item.ItemShortcut.ToString())) ?? this.AddAction(item.ItemShortcut.ToString(), item.ItemShortcut.ToString());
        if (hotKeyAction != null)
        {
          if (hotKeyAction.Controls.Any<BarItem>())
          {
            hotKeyAction.Controls.Add(item);
            return (HotKeyAction) null;
          }
          hotKeyAction.Caption = item.Caption.Replace("\n", "").Replace("\r", "");
          hotKeyAction.Description = item.Description.Replace("\n", "").Replace("\r", "");
          hotKeyAction.Controls.Add(item);
        }
        return hotKeyAction;
      }
      catch (Exception ex)
      {
        HotKeyManager._log.Debug(ex, "Error in HotKeyManager.CompleteAction");
      }
      return (HotKeyAction) null;
    }
  }

  private HotKeyAction AddAction(string curHotKey, string defaultHotKey)
  {
    lock (this._syncObj)
    {
      try
      {
        HotKeyAction hotKeyAction = this.ParseString(curHotKey);
        if (hotKeyAction == null)
          return (HotKeyAction) null;
        hotKeyAction.DefaultHotKey = defaultHotKey;
        if (this._actions.Contains(hotKeyAction))
          return (HotKeyAction) null;
        this._actions.Add(hotKeyAction);
        hotKeyAction.HotKeyChanged += new EventHandler<HotKeyChangedEventArgs>(this.ActionHotKeyChanged);
        return hotKeyAction;
      }
      catch (Exception ex)
      {
        HotKeyManager._log.Debug(ex, "Error in HotKeyManager.AddAction");
      }
      return (HotKeyAction) null;
    }
  }

  private HotKeyAction AddActionByTag(string curHotKey, string tag)
  {
    lock (this._syncObj)
    {
      try
      {
        HotKeyAction hotKeyAction = this.ParseString(curHotKey);
        if (hotKeyAction == null)
          return (HotKeyAction) null;
        hotKeyAction.Tag = tag;
        if (this._actions.Contains(hotKeyAction))
          return (HotKeyAction) null;
        this._actions.Add(hotKeyAction);
        return hotKeyAction;
      }
      catch (Exception ex)
      {
        HotKeyManager._log.Debug(ex, "Error in HotKeyManager.AddAction");
      }
      return (HotKeyAction) null;
    }
  }

  private void ScanControlInternal(BarItems items)
  {
    lock (this._syncObj)
    {
      try
      {
        List<HotKeyAction> newActions = new List<HotKeyAction>();
        foreach (object obj in (CollectionBase) items)
        {
          if (obj is BarItem barItem && barItem.ItemShortcut != (BarShortcut) null && barItem.ItemShortcut.IsExist)
          {
            HotKeyAction hotKeyAction = this.CompleteAction(barItem);
            if (hotKeyAction != null)
              newActions.Add(hotKeyAction);
          }
        }
        this.OnControlScanned(newActions);
      }
      catch (Exception ex)
      {
        HotKeyManager._log.Debug(ex, "Error in HotKeyManager.ScanControlInternal");
      }
    }
  }

  private static string GetNode(XmlNode node, string nodeName)
  {
    return node.SelectSingleNode(nodeName)?.InnerXml;
  }

  private void ActionHotKeyChanged(object sender, HotKeyChangedEventArgs e)
  {
    try
    {
      e.Action.Controls.ForEach((Action<BarItem>) (c => c.ItemShortcut = e.Action.ToShortcut()));
      this.OnHotKeyChanged(e);
    }
    catch (Exception ex)
    {
      HotKeyManager._log.Debug(ex, "Error in HotKeyManager.ActionHotKeyChanged");
    }
  }

  private HotKeyAction ParseString(string input)
  {
    HotKeyAction hotKeyAction = new HotKeyAction();
    hotKeyAction.FromString(input);
    return hotKeyAction;
  }

  public IEnumerator<HotKeyAction> GetEnumerator()
  {
    lock (this._syncObj)
    {
      foreach (HotKeyAction action in this._actions)
        yield return action;
    }
  }

  IEnumerator IEnumerable.GetEnumerator() => (IEnumerator) this.GetEnumerator();
}
