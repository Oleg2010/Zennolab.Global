// Decompiled with JetBrains decompiler
// Type: Global.HotKeys.HotKeysResetEventArgs
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Global.HotKeys;

public class HotKeysResetEventArgs : EventArgs
{
  public List<string> OldHotKeys { get; set; }

  public List<string> NewHotKeys { get; set; }

  public HotKeysResetEventArgs(List<string> oldHotKeys, List<string> newHotKeys)
  {
    this.OldHotKeys = oldHotKeys;
    this.NewHotKeys = newHotKeys;
  }
}
