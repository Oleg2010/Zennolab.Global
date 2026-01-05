// Decompiled with JetBrains decompiler
// Type: Global.Browser.CookieContainerLocal
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Linq;
using ZennoLab.InterfacesLibrary.ProjectModel;

#nullable disable
namespace Global.Browser;

public class CookieContainerLocal : CookieContainerBase
{
  protected readonly List<CookieItemLocal> _defaultItems = new List<CookieItemLocal>();

  public CookieItemLocal[] DefaultItems => this._defaultItems.ToArray();

  public CookieContainerLocal(IEnumerable<string> cookies)
  {
    if (cookies == null)
      return;
    foreach (string cookie in cookies)
    {
      string[] parts = cookie.Trim().Split(new string[1]
      {
        "="
      }, 2, StringSplitOptions.None);
      if (parts.Length == 2 && !this._defaultItems.Any<CookieItemLocal>((Func<CookieItemLocal, bool>) (c => c.Name == parts[0] && c.Value == parts[1])))
        this._defaultItems.Add(new CookieItemLocal(parts[0], parts[1]));
    }
  }

  public override void Add(IEnumerable<ICookieItem> items)
  {
    List<ICookieItem> list = items != null ? items.ToList<ICookieItem>() : (List<ICookieItem>) null;
    if (list == null || !list.Any<ICookieItem>())
      return;
    lock (this._items)
    {
      foreach (ICookieItem cookieItem1 in list)
      {
        ICookieItem item = cookieItem1;
        try
        {
          string baseDomain = CookieContainerBase.GetBaseDomain(item.Host);
          if (!this._items.ContainsKey(baseDomain))
            this._items.Add(baseDomain, new List<ICookieItem>());
          List<ICookieItem> source = this._items[baseDomain];
          ICookieItem cookieItem2 = source.FirstOrDefault<ICookieItem>((Func<ICookieItem, bool>) (c => c.Host == item.Host && c.Path == item.Path && c.Name == item.Name));
          if (cookieItem2 != null)
            source.Remove(cookieItem2);
          source.Add(item);
        }
        catch (Exception ex)
        {
          CookieContainerBase._log.Debug<Exception>(ex);
        }
      }
    }
  }

  public override IEnumerable<string> GetPairs(string host, string path, bool isSecure)
  {
    IEnumerable<ICookieItem> source = this.Get(host, path, isSecure);
    return source == null ? (IEnumerable<string>) null : (IEnumerable<string>) source.Select<ICookieItem, string>((Func<ICookieItem, string>) (i => $"{i.Name}={i.Value}")).ToList<string>();
  }

  public override IEnumerable<ICookieItem> Get(string host, string path, bool isSecure)
  {
    lock (this._items)
    {
      try
      {
        DateTime now = DateTime.Now;
        string baseDomain = CookieContainerBase.GetBaseDomain(host);
        List<ICookieItem> cookieItemList = new List<ICookieItem>();
        List<string> stringList = (List<string>) null;
        if (this._items.ContainsKey(baseDomain))
        {
          foreach (ICookieItem cookieItem in this._items[baseDomain])
          {
            string path1 = cookieItem.Path;
            string str = path1.Length <= 0 || path1.Last<char>() != '/' ? path1 : path1.Substring(0, path1.Length - 1);
            if ((!cookieItem.IsSecure || isSecure) && (cookieItem.NormalizedHost.Equals(host, StringComparison.InvariantCultureIgnoreCase) || cookieItem.IsDomain && host.EndsWith(cookieItem.Host)) && (string.IsNullOrWhiteSpace(str) || path.StartsWith(str)))
            {
              if (cookieItem.Expiry >= now || cookieItem.IsSession)
              {
                cookieItemList.Add(cookieItem);
              }
              else
              {
                if (stringList == null)
                  stringList = new List<string>();
                stringList.Add(cookieItem.Name);
              }
            }
          }
        }
        foreach (CookieItemLocal defaultItem in this._defaultItems)
        {
          CookieItemLocal item = defaultItem;
          if (cookieItemList.FindIndex((Predicate<ICookieItem>) (c => c.Name == item.Name)) < 0 && (stringList == null || stringList.IndexOf(item.Name) < 0))
            cookieItemList.Add((ICookieItem) item);
        }
        cookieItemList.Sort((IComparer<ICookieItem>) CookieItemComparer.Instance);
        return (IEnumerable<ICookieItem>) cookieItemList;
      }
      catch (Exception ex)
      {
        CookieContainerBase._log.Debug<Exception>(ex);
      }
      return (IEnumerable<ICookieItem>) null;
    }
  }
}
