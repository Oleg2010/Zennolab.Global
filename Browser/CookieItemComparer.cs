// Decompiled with JetBrains decompiler
// Type: Global.Browser.CookieItemComparer
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using ZennoLab.InterfacesLibrary.ProjectModel;

#nullable disable
namespace Global.Browser;

public class CookieItemComparer : IComparer<ICookieItem>
{
  private static readonly Lazy<CookieItemComparer> _instance = new Lazy<CookieItemComparer>((Func<CookieItemComparer>) (() => new CookieItemComparer()));

  private CookieItemComparer()
  {
  }

  public static CookieItemComparer Instance => CookieItemComparer._instance.Value;

  public int Compare(ICookieItem x, ICookieItem y)
  {
    if (x == y)
      return 0;
    if (x == null)
      return -1;
    if (y == null)
      return 1;
    if (x.Path.Length == y.Path.Length)
    {
      if (x.Expiry == y.Expiry)
        return 0;
      return !(x.Expiry > y.Expiry) ? -1 : 1;
    }
    return x.Path.Length >= y.Path.Length ? -1 : 1;
  }
}
