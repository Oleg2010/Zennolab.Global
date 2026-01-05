// Decompiled with JetBrains decompiler
// Type: Global.Browser.CookieContainerBase
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoExtensions;
using NLog;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml;
using ZennoLab.InterfacesLibrary.ProjectModel;

#nullable disable
namespace Global.Browser;

public class CookieContainerBase : ICookieContainer
{
  protected static readonly Logger _log = LogManager.GetCurrentClassLogger();
  protected static readonly ConcurrentDictionary<string, CookieContainerBase.CachedDomain> _cacheDomains = new ConcurrentDictionary<string, CookieContainerBase.CachedDomain>();
  protected readonly Dictionary<string, List<ICookieItem>> _items = new Dictionary<string, List<ICookieItem>>();
  protected readonly List<string> _domains = new List<string>();
  private static ThreadLocal<DateTime?> _lastRefresh;
  protected static readonly char[] _illegalNameCharacters = new char[32 /*0x20*/]
  {
    '\u0001',
    '\u0002',
    '\u0003',
    '\u0004',
    '\u0005',
    '\u0006',
    '\a',
    '\b',
    '\t',
    '\n',
    '\v',
    '\f',
    '\r',
    '\u000E',
    '\u000F',
    '\u0010',
    '\u0011',
    '\u0012',
    '\u0013',
    '\u0014',
    '\u0015',
    '\u0016',
    '\u0017',
    '\u0018',
    '\u0019',
    '\u001A',
    '\u001B',
    '\u001C',
    '\u001D',
    '\u001E',
    '\u001F',
    char.MinValue
  };
  protected static readonly char[] _illegalValueCharacters = new char[32 /*0x20*/]
  {
    '\u0001',
    '\u0002',
    '\u0003',
    '\u0004',
    '\u0005',
    '\u0006',
    '\a',
    '\b',
    '\n',
    '\v',
    '\f',
    '\r',
    '\u000E',
    '\u000F',
    '\u0010',
    '\u0011',
    '\u0012',
    '\u0013',
    '\u0014',
    '\u0015',
    '\u0016',
    '\u0017',
    '\u0018',
    '\u0019',
    '\u001A',
    '\u001B',
    '\u001C',
    '\u001D',
    '\u001E',
    '\u001F',
    ';',
    char.MinValue
  };

  public bool IgnoreEvents { get; set; }

  public event EventHandler<CookieContainerEventArgs> ImportCookie;

  public event EventHandler<CookieContainerEventArgs> ExportCookie;

  public event EventHandler<CookieContainerEventArgs> RemoveCookie;

  public event Action<string> ClearCookie;

  public CookieContainerBase()
  {
  }

  public CookieContainerBase(ICookieContainer container) => this.Add(container);

  public void UpdateCookieContainer()
  {
    if (this.IgnoreEvents)
      return;
    CookieContainerEventArgs e = new CookieContainerEventArgs();
    this.OnImportCookie(e);
    if (e.Cookies == null)
      return;
    lock (this._items)
    {
      bool ignoreEvents = this.IgnoreEvents;
      try
      {
        this.IgnoreEvents = true;
        this.Clear(false);
        this.Add(this.Parse(e.Cookies));
      }
      finally
      {
        this.IgnoreEvents = ignoreEvents;
      }
    }
  }

  public void UpdateCookieInstance()
  {
    if (this.IgnoreEvents)
      return;
    this.OnExportCookie(new CookieContainerEventArgs()
    {
      Cookies = this.Export()
    });
  }

  public ICookieItem Create(
    string host,
    string path,
    string name,
    string value,
    DateTime expiry,
    bool isSecure = false,
    bool isHttpOnly = false,
    bool isSession = false)
  {
    return (ICookieItem) new CookieItem(host, path, name, value, expiry, !string.IsNullOrWhiteSpace(host) && host[0] == '.', isSecure, isHttpOnly, isSession, "Unspecified", "Medium");
  }

  public ICookieItem Create(
    string host,
    string path,
    string name,
    string value,
    DateTime expiry,
    bool isSecure,
    bool isHttpOnly,
    bool isSession,
    string sameSite,
    string priority)
  {
    return (ICookieItem) new CookieItem(host, path, name, value, expiry, !string.IsNullOrWhiteSpace(host) && host[0] == '.', isSecure, isHttpOnly, isSession, sameSite, priority);
  }

  public void Add(ICookieItem item)
  {
    if (item == null)
      return;
    lock (this._items)
    {
      this.UpdateCookieContainer();
      try
      {
        string baseDomain = CookieContainerBase.GetBaseDomain(item.Host);
        if (!this._items.ContainsKey(baseDomain))
          this._items.Add(baseDomain, new List<ICookieItem>());
        List<ICookieItem> source = this._items[baseDomain];
        ICookieItem cookieItem = source.FirstOrDefault<ICookieItem>((Func<ICookieItem, bool>) (c => c.Host == item.Host && c.Path == item.Path && c.Name == item.Name));
        if (cookieItem != null)
          source.Remove(cookieItem);
        source.Add(item);
        if (this._domains.Contains(item.NormalizedHost))
          return;
        this._domains.Add(item.NormalizedHost);
      }
      catch (Exception ex)
      {
        CookieContainerBase._log.Debug<Exception>(ex);
      }
      finally
      {
        this.UpdateCookieInstance();
      }
    }
  }

  public virtual void Add(IEnumerable<ICookieItem> items)
  {
    List<ICookieItem> list = items != null ? items.ToList<ICookieItem>() : (List<ICookieItem>) null;
    if (list == null || !list.Any<ICookieItem>())
      return;
    lock (this._items)
    {
      this.UpdateCookieContainer();
      try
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
            if (!this._domains.Contains(item.NormalizedHost))
              this._domains.Add(item.NormalizedHost);
          }
          catch (Exception ex)
          {
            CookieContainerBase._log.Debug<Exception>(ex);
          }
        }
      }
      finally
      {
        this.UpdateCookieInstance();
      }
    }
  }

  public void Add(ICookieContainer container)
  {
    if (container == null)
      return;
    lock (this._items)
    {
      byte[] cookiesBytes = container.Export();
      if (cookiesBytes == null || cookiesBytes.Length == 0)
        return;
      this.UpdateCookieContainer();
      this.IgnoreEvents = true;
      try
      {
        this.Add(this.Parse(cookiesBytes));
      }
      finally
      {
        this.IgnoreEvents = false;
        this.UpdateCookieInstance();
      }
    }
  }

  public void Remove(ICookieItem item)
  {
    if (item == null)
      return;
    lock (this._items)
    {
      this.UpdateCookieContainer();
      try
      {
        string baseDomain = CookieContainerBase.GetBaseDomain(item.Host);
        if (!this._items.ContainsKey(baseDomain))
          return;
        List<ICookieItem> source = this._items[baseDomain];
        ICookieItem exist = source.FirstOrDefault<ICookieItem>((Func<ICookieItem, bool>) (c => c.Host == item.Host && c.Path == item.Path && c.Name == item.Name));
        if (exist == null)
          return;
        source.Remove(exist);
        if (!source.Any<ICookieItem>())
          this._items.Remove(baseDomain);
        if (!source.All<ICookieItem>((Func<ICookieItem, bool>) (i => i.NormalizedHost != exist.NormalizedHost)))
          return;
        this._domains.Remove(item.NormalizedHost);
      }
      catch (Exception ex)
      {
        CookieContainerBase._log.Debug<Exception>(ex);
      }
      finally
      {
        if (!this.IgnoreEvents)
          this.OnRemoveCookie(new CookieContainerEventArgs()
          {
            Cookies = Encoding.UTF8.GetBytes(item.ToString())
          });
      }
    }
  }

  public void Remove(IEnumerable<ICookieItem> items)
  {
    List<ICookieItem> list = items != null ? items.ToList<ICookieItem>() : (List<ICookieItem>) null;
    if (list == null || !list.Any<ICookieItem>())
      return;
    lock (this._items)
    {
      this.UpdateCookieContainer();
      try
      {
        foreach (ICookieItem cookieItem in list)
        {
          ICookieItem item = cookieItem;
          try
          {
            string baseDomain = CookieContainerBase.GetBaseDomain(item.Host);
            if (this._items.ContainsKey(baseDomain))
            {
              List<ICookieItem> source = this._items[baseDomain];
              ICookieItem exist = source.FirstOrDefault<ICookieItem>((Func<ICookieItem, bool>) (c => c.Host == item.Host && c.Path == item.Path && c.Name == item.Name));
              if (exist != null)
              {
                source.Remove(exist);
                if (!source.Any<ICookieItem>())
                  this._items.Remove(baseDomain);
                if (source.All<ICookieItem>((Func<ICookieItem, bool>) (i => i.NormalizedHost != exist.NormalizedHost)))
                  this._domains.Remove(item.NormalizedHost);
              }
            }
          }
          catch (Exception ex)
          {
            CookieContainerBase._log.Debug<Exception>(ex);
          }
        }
      }
      finally
      {
        if (!this.IgnoreEvents)
          this.OnRemoveCookie(new CookieContainerEventArgs()
          {
            Cookies = Encoding.UTF8.GetBytes(this.ExportInternal((IEnumerable<ICookieItem>) list))
          });
      }
    }
  }

  public void Remove(ICookieContainer container)
  {
    if (container == null)
      return;
    lock (this._items)
    {
      byte[] cookiesBytes = container.Export();
      if (cookiesBytes == null || cookiesBytes.Length == 0)
        return;
      this.UpdateCookieContainer();
      this.IgnoreEvents = true;
      try
      {
        this.Remove(this.Parse(cookiesBytes));
      }
      finally
      {
        this.IgnoreEvents = false;
        this.OnRemoveCookie(new CookieContainerEventArgs()
        {
          Cookies = container.Export()
        });
      }
    }
  }

  private void Clear(bool sendEvent)
  {
    lock (this._items)
    {
      try
      {
        foreach (KeyValuePair<string, List<ICookieItem>> keyValuePair in this._items)
          keyValuePair.Value.Clear();
        this._items.Clear();
        this._domains.Clear();
      }
      catch (Exception ex)
      {
        CookieContainerBase._log.Debug<Exception>(ex);
      }
      finally
      {
        if (sendEvent)
          this.OnClearCookie(string.Empty);
      }
    }
  }

  public void Clear() => this.Clear(true);

  public void Clear(string domainFilter)
  {
    if (string.IsNullOrEmpty(domainFilter))
    {
      this.Clear(true);
    }
    else
    {
      lock (this._items)
      {
        try
        {
          Regex regex = new Regex(domainFilter);
          List<string> stringList = new List<string>();
          foreach (string domain in this._domains)
          {
            if (regex.IsMatch(domain))
              stringList.Add(domain);
          }
          foreach (string key in stringList)
          {
            this._domains.Remove(key);
            List<ICookieItem> cookieItemList;
            if (this._items.TryGetValue(key, out cookieItemList))
            {
              cookieItemList.Clear();
              this._items.Remove(key);
            }
          }
        }
        catch (Exception ex)
        {
          CookieContainerBase._log.Debug<Exception>(ex);
        }
        finally
        {
          this.OnClearCookie(domainFilter);
        }
      }
    }
  }

  public void Refresh()
  {
    lock (this._items)
    {
      DateTime now = DateTime.Now;
      if (CookieContainerBase._lastRefresh != null && CookieContainerBase._lastRefresh.IsValueCreated && now - CookieContainerBase._lastRefresh.Value.Value < TimeSpan.FromSeconds(1.0))
        return;
      CookieContainerBase._lastRefresh = new ThreadLocal<DateTime?>()
      {
        Value = new DateTime?(now)
      };
      bool ignoreEvents = this.IgnoreEvents;
      try
      {
        this.IgnoreEvents = false;
        this.UpdateCookieContainer();
      }
      finally
      {
        this.IgnoreEvents = ignoreEvents;
      }
    }
  }

  public IEnumerable<string> Domains
  {
    get
    {
      lock (this._items)
      {
        this.UpdateCookieContainer();
        return (IEnumerable<string>) this._domains.ToList<string>();
      }
    }
  }

  public IEnumerable<string> GetPairs(string host)
  {
    return (IEnumerable<string>) this.Get(host).Select<ICookieItem, string>((Func<ICookieItem, string>) (i => $"{i.Name}={i.Value}")).ToList<string>();
  }

  public IEnumerable<ICookieItem> Get(string host)
  {
    lock (this._items)
    {
      List<ICookieItem> cookieItemList = new List<ICookieItem>();
      this.UpdateCookieContainer();
      try
      {
        DateTime now = DateTime.Now;
        string baseDomain = CookieContainerBase.GetBaseDomain(host);
        if (this._items.ContainsKey(baseDomain))
        {
          foreach (ICookieItem cookieItem in this._items[baseDomain])
          {
            if ((cookieItem.Expiry >= now || cookieItem.IsSession) && (cookieItem.NormalizedHost.Equals(host, StringComparison.OrdinalIgnoreCase) || CookieContainerBase.GetWwwNormalized(cookieItem.NormalizedHost).Equals(host, StringComparison.OrdinalIgnoreCase) || cookieItem.IsDomain && host.EndsWith(cookieItem.Host)))
              cookieItemList.Add(cookieItem);
          }
        }
      }
      catch (Exception ex)
      {
        CookieContainerBase._log.Debug<Exception>(ex);
      }
      cookieItemList.Sort((IComparer<ICookieItem>) CookieItemComparer.Instance);
      return (IEnumerable<ICookieItem>) cookieItemList;
    }
  }

  public IEnumerable<string> GetPairs(string host, string path)
  {
    return (IEnumerable<string>) this.Get(host, path).Select<ICookieItem, string>((Func<ICookieItem, string>) (i => $"{i.Name}={i.Value}")).ToList<string>();
  }

  public IEnumerable<ICookieItem> Get(string host, string path)
  {
    lock (this._items)
    {
      List<ICookieItem> cookieItemList = new List<ICookieItem>();
      this.UpdateCookieContainer();
      try
      {
        DateTime now = DateTime.Now;
        string baseDomain = CookieContainerBase.GetBaseDomain(host);
        if (this._items.ContainsKey(baseDomain))
        {
          foreach (ICookieItem cookieItem in this._items[baseDomain])
          {
            string path1 = cookieItem.Path;
            string str = path1.Length <= 0 || path1.Last<char>() != '/' ? path1 : path1.Substring(0, path1.Length - 1);
            if ((cookieItem.Expiry >= now || cookieItem.IsSession) && (cookieItem.NormalizedHost.Equals(host, StringComparison.OrdinalIgnoreCase) || CookieContainerBase.GetWwwNormalized(cookieItem.NormalizedHost).Equals(host, StringComparison.OrdinalIgnoreCase) || cookieItem.IsDomain && host.EndsWith(cookieItem.Host)) && (string.IsNullOrWhiteSpace(str) || path.StartsWith(str, StringComparison.OrdinalIgnoreCase)))
              cookieItemList.Add(cookieItem);
          }
        }
      }
      catch (Exception ex)
      {
        CookieContainerBase._log.Debug<Exception>(ex);
      }
      cookieItemList.Sort((IComparer<ICookieItem>) CookieItemComparer.Instance);
      return (IEnumerable<ICookieItem>) cookieItemList;
    }
  }

  public virtual IEnumerable<string> GetPairs(string host, string path, bool isSecure)
  {
    return (IEnumerable<string>) this.Get(host, path, isSecure).Select<ICookieItem, string>((Func<ICookieItem, string>) (i => $"{i.Name}={i.Value}")).ToList<string>();
  }

  public virtual IEnumerable<ICookieItem> Get(string host, string path, bool isSecure)
  {
    lock (this._items)
    {
      List<ICookieItem> cookieItemList = new List<ICookieItem>();
      this.UpdateCookieContainer();
      try
      {
        DateTime now = DateTime.Now;
        string baseDomain = CookieContainerBase.GetBaseDomain(host);
        if (this._items.ContainsKey(baseDomain))
        {
          foreach (ICookieItem cookieItem in this._items[baseDomain])
          {
            string path1 = cookieItem.Path;
            string str = path1.Length <= 0 || path1.Last<char>() != '/' ? path1 : path1.Substring(0, path1.Length - 1);
            if ((!cookieItem.IsSecure || isSecure) && (cookieItem.Expiry >= now || cookieItem.IsSession) && (cookieItem.NormalizedHost.Equals(host, StringComparison.OrdinalIgnoreCase) || CookieContainerBase.GetWwwNormalized(cookieItem.NormalizedHost).Equals(host, StringComparison.OrdinalIgnoreCase) || cookieItem.IsDomain && host.EndsWith(cookieItem.Host)) && (string.IsNullOrWhiteSpace(str) || path.StartsWith(str, StringComparison.OrdinalIgnoreCase)))
              cookieItemList.Add(cookieItem);
          }
        }
      }
      catch (Exception ex)
      {
        CookieContainerBase._log.Debug<Exception>(ex);
      }
      cookieItemList.Sort((IComparer<ICookieItem>) CookieItemComparer.Instance);
      return (IEnumerable<ICookieItem>) cookieItemList;
    }
  }

  public void Import(byte[] cookies)
  {
    try
    {
      this.Add(this.Parse(cookies));
    }
    catch (Exception ex)
    {
      CookieContainerBase._log.Debug<Exception>(ex);
    }
  }

  public byte[] Export()
  {
    try
    {
      return Encoding.UTF8.GetBytes(this.ExportInternal());
    }
    catch (Exception ex)
    {
      CookieContainerBase._log.Debug<Exception>(ex);
    }
    return (byte[]) null;
  }

  public string ExportStr()
  {
    try
    {
      return this.ExportInternal();
    }
    catch (Exception ex)
    {
      CookieContainerBase._log.Debug<Exception>(ex);
    }
    return (string) null;
  }

  protected string ExportInternal()
  {
    StringBuilder stringBuilder = new StringBuilder();
    foreach (KeyValuePair<string, List<ICookieItem>> keyValuePair in this._items)
    {
      foreach (ICookieItem cookieItem in keyValuePair.Value)
        stringBuilder.AppendLine(cookieItem.ToString());
    }
    return stringBuilder.ToString();
  }

  protected string ExportInternal(IEnumerable<ICookieItem> items)
  {
    if (items == null)
      return string.Empty;
    StringBuilder stringBuilder = new StringBuilder();
    foreach (ICookieItem cookieItem in items)
      stringBuilder.AppendLine(cookieItem.ToString());
    return stringBuilder.ToString();
  }

  public IEnumerable<ICookieItem> Parse(byte[] cookiesBytes)
  {
    if (cookiesBytes == null)
      return (IEnumerable<ICookieItem>) null;
    string[] strArray1 = Encoding.UTF8.GetString(cookiesBytes).Split(new string[1]
    {
      Environment.NewLine
    }, StringSplitOptions.RemoveEmptyEntries);
    List<ICookieItem> cookieItemList = new List<ICookieItem>();
    foreach (string str in strArray1)
    {
      if (!string.IsNullOrWhiteSpace(str))
      {
        try
        {
          string[] strArray2 = str.Split('\t');
          bool boolean1 = Convert.ToBoolean(strArray2[1]);
          bool boolean2 = Convert.ToBoolean(strArray2[3]);
          bool isSession = false;
          bool isHttpOnly = false;
          if (strArray2.Length > 7)
            isHttpOnly = Convert.ToBoolean(strArray2[7]);
          if (strArray2.Length > 8)
            isSession = Convert.ToBoolean(strArray2[8]);
          DateTime result;
          if (string.IsNullOrWhiteSpace(strArray2[4]))
            result = DateTime.MinValue;
          else if (!DateTime.TryParse(strArray2[4], (IFormatProvider) CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
          {
            try
            {
              double time = Math.Min(2000000000.0, Convert.ToDouble(strArray2[4]));
              result = time >= 0.0 ? TimeUtils.FromSecondsSinceEpoch(time) : DateTime.MinValue;
            }
            catch
            {
              result = DateTime.MinValue;
            }
          }
          string host = strArray2[0];
          if (host.StartsWith("#HttpOnly_", StringComparison.OrdinalIgnoreCase))
          {
            host = host.Substring("#HttpOnly_".Length);
            isHttpOnly = true;
          }
          string sameSite = "Unspecified";
          if (strArray2.Length > 9)
            sameSite = strArray2[9];
          string priority = "Medium";
          if (strArray2.Length > 10)
            priority = strArray2[10];
          cookieItemList.Add((ICookieItem) new CookieItem(host, strArray2[2], strArray2[5], strArray2[6], result, boolean1, boolean2, isHttpOnly, isSession, sameSite, priority));
        }
        catch (Exception ex)
        {
          CookieContainerBase._log.Debug<Exception>(ex);
        }
      }
    }
    return (IEnumerable<ICookieItem>) cookieItemList;
  }

  [Obsolete("Use ParseHeaders instead", true)]
  public IEnumerable<ICookieItem> ParseXml(string cookieXml, string headers, string url)
  {
    List<ICookieItem> xml = new List<ICookieItem>();
    try
    {
      if (!string.IsNullOrEmpty(cookieXml))
      {
        XmlDocument xmlDocument = new XmlDocument();
        Regex regex1 = new Regex("<(.*?)>.*?</\\1>");
        Regex regex2 = new Regex("(?<=<)(.*?)(?=>.*?</\\1>)");
        Regex regex3 = new Regex("(?<=<.*?>.*?</).*?(?=>)");
        Regex regex4 = new Regex("(?<=[\\d\\.]).*");
        string input1 = cookieXml;
        MatchCollection matchCollection = regex1.Matches(input1);
        SortedList<string, string> sortedList = new SortedList<string, string>();
        string[] strArray1 = new string[9]
        {
          "&amp;",
          "&apos;",
          "&quot;",
          "&lt;",
          "&gt;",
          "%",
          "{",
          "}",
          ":"
        };
        int num = 0;
        foreach (Match match1 in matchCollection)
        {
          if (match1.Success)
          {
            string str1 = match1.Value;
            Match match2 = regex2.Match(str1);
            if (match2.Success)
            {
              string str2 = match2.Value;
              string replacement = str2;
              bool flag = false;
              if (regex4.IsMatch(str2))
              {
                replacement = "_" + str2;
                flag = true;
              }
              foreach (string oldValue in strArray1)
              {
                if (replacement.Contains(oldValue))
                {
                  replacement = replacement.Replace(oldValue, $"_{num++}");
                  flag = true;
                }
              }
              if (flag)
              {
                string key = CookieContainerBase.UnescapeXmlSymbols(str2);
                if (!sortedList.ContainsKey(key))
                  sortedList.Add(key, replacement);
                string input2 = regex2.Replace(str1, replacement);
                string newValue = regex3.Replace(input2, replacement);
                cookieXml = cookieXml.Replace(str1, newValue);
              }
            }
          }
        }
        xmlDocument.LoadXml(cookieXml);
        foreach (XmlNode xmlNode1 in xmlDocument.GetElementsByTagName("cookie"))
        {
          XmlNode namedItem1 = xmlNode1.Attributes?.GetNamedItem("key");
          if (namedItem1 != null && !string.IsNullOrEmpty(namedItem1.InnerText))
          {
            string[] strArray2 = namedItem1.InnerText.Split(new string[1]
            {
              ","
            }, StringSplitOptions.None);
            if (strArray2.Length == 3)
            {
              string host = strArray2[0].Trim();
              string path = strArray2[1];
              string name = strArray2[2];
              if (!string.IsNullOrWhiteSpace(name))
              {
                DateTime result = DateTime.MinValue;
                bool flag = false;
                XmlNode namedItem2 = xmlNode1.Attributes.GetNamedItem("expire");
                if (namedItem2 != null && !string.IsNullOrEmpty(namedItem2.InnerText))
                  flag = DateTime.TryParse(namedItem2.InnerText, out result);
                XmlNode namedItem3 = xmlNode1.Attributes.GetNamedItem("secure");
                bool isSecure = namedItem3 != null && namedItem3.InnerText.Trim().Equals("yes");
                string str = name.Replace(' ', '_');
                XmlNode xmlNode2 = sortedList.ContainsKey(str) ? xmlNode1.SelectSingleNode(sortedList[str]) : xmlNode1.SelectSingleNode(str);
                if (xmlNode2 != null && !string.IsNullOrEmpty(xmlNode2.InnerText))
                {
                  string value = xmlNode2.InnerText;
                  bool isHttpOnly = false;
                  Uri uri = (Uri) null;
                  try
                  {
                    try
                    {
                      uri = new Uri(url);
                    }
                    catch
                    {
                      if (!url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                        url = "http://" + url;
                      uri = new Uri(url);
                    }
                  }
                  catch
                  {
                  }
                  string setCookieMatch = new Regex($"(?<=[Ss]et-[Cc]ookie:\\s*{Regex.Escape(name)}\\s*=\\s*{Regex.Escape(value)}).*").Matches(headers).Cast<Match>().FirstOrDefault<Match>((Func<Match, bool>) (m => m.Success))?.Value;
                  if (setCookieMatch != null)
                  {
                    isSecure = setCookieMatch.Contains("Secure");
                    isHttpOnly = setCookieMatch.Contains("HttpOnly");
                  }
                  if (!CookieContainerBase.CheckDomain(uri, ref host))
                    CookieContainerBase._log.Trace($"Check domain fail! url = {url}{formatHeaderForMsg()}");
                  else if (!CookieContainerBase.CheckPath(uri, ref path))
                    CookieContainerBase._log.Trace($"Check path fail! url = {url}{formatHeaderForMsg()}");
                  else if (!CookieContainerBase.CheckPrefixes(uri, name, host, path, isSecure))
                    CookieContainerBase._log.Trace($"Check prefixes fail! url = {url}{formatHeaderForMsg()}");
                  else
                    xml.Add((ICookieItem) new CookieItem(host, path, name, value, flag ? result : DateTime.MinValue, !string.IsNullOrWhiteSpace(host) && host[0] == '.', isSecure, isHttpOnly, result == DateTime.MinValue, "Unspecified", "Medium"));

                  string formatHeaderForMsg()
                  {
                    if (setCookieMatch == null)
                      return "";
                    return $" header = {name}={value}{setCookieMatch}";
                  }
                }
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      CookieContainerBase._log.Debug<Exception>(ex);
    }
    return (IEnumerable<ICookieItem>) xml;
  }

  public IEnumerable<ICookieItem> ParseHeaders(IEnumerable<string> headers, string url)
  {
    List<ICookieItem> headers1 = new List<ICookieItem>();
    try
    {
      DateTime now = DateTime.Now;
      Regex regex = new Regex("(?<=[Ss]et-[Cc]ookie:\\s*).*");
      foreach (string header1 in headers)
      {
        string header = header1;
        Match match = regex.Match(header);
        if (match.Success)
        {
          string host = string.Empty;
          string path = "/";
          string empty1 = string.Empty;
          string empty2 = string.Empty;
          DateTime expiry = DateTime.MinValue;
          bool isSecure = false;
          bool isHttpOnly = false;
          string sameSite = "Unspecified";
          string priority = "Medium";
          List<string> list = ((IEnumerable<string>) match.Value.Split(new string[1]
          {
            ";"
          }, StringSplitOptions.RemoveEmptyEntries)).Select<string, string>((Func<string, string>) (s => s.Trim())).ToList<string>();
          if (list.Count != 0)
          {
            string[] strArray = list[0].Split(new string[1]
            {
              "="
            }, 2, StringSplitOptions.None);
            if (strArray.Length == 2)
            {
              string name = strArray[0];
              string str1 = strArray[1];
              bool flag = false;
              for (int index = 1; index < list.Count; ++index)
              {
                string str2 = list[index];
                if (str2.StartsWith("Expires=", StringComparison.OrdinalIgnoreCase))
                {
                  if (!flag)
                  {
                    try
                    {
                      expiry = DateTime.Parse(str2.Substring("Expires=".Length));
                    }
                    catch (Exception ex)
                    {
                      CookieContainerBase._log.Trace(ex, "Error parse Expires in CookieContainer.ParseHeaders. " + header);
                      continue;
                    }
                  }
                  else
                    continue;
                }
                if (str2.StartsWith("Max-Age=", StringComparison.OrdinalIgnoreCase))
                {
                  flag = true;
                  try
                  {
                    int int32 = Convert.ToInt32(str2.Substring("Max-Age=".Length));
                    if (int32 > 0)
                      expiry = now.AddSeconds((double) int32);
                    else
                      continue;
                  }
                  catch (Exception ex)
                  {
                    CookieContainerBase._log.Trace(ex, "Error parse Max-Age in CookieContainer.ParseHeader. " + header);
                    continue;
                  }
                }
                if (str2.StartsWith("Domain=", StringComparison.OrdinalIgnoreCase))
                  host = str2.Substring("Domain=".Length);
                if (str2.StartsWith("Path=", StringComparison.OrdinalIgnoreCase))
                  path = str2.Substring("Path=".Length);
                if (str2.StartsWith("Secure", StringComparison.OrdinalIgnoreCase))
                  isSecure = true;
                if (str2.StartsWith("HttpOnly", StringComparison.OrdinalIgnoreCase))
                  isHttpOnly = true;
                if (str2.StartsWith("SameSite=", StringComparison.OrdinalIgnoreCase))
                  sameSite = str2.Substring("SameSite=".Length);
                if (str2.StartsWith("Priority=", StringComparison.OrdinalIgnoreCase))
                  priority = str2.Substring("Priority=".Length);
              }
              Uri uri = (Uri) null;
              try
              {
                try
                {
                  uri = new Uri(url);
                }
                catch
                {
                  if (!url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                    url = "http://" + url;
                  uri = new Uri(url);
                }
              }
              catch
              {
              }
              if (!CookieContainerBase.CheckDomain(uri, ref host))
                CookieContainerBase._log.Trace($"Check domain fail! url = {url}{formatHeaderForMsg()}");
              else if (!CookieContainerBase.CheckPath(uri, ref path))
                CookieContainerBase._log.Trace($"Check path fail! url = {url}{formatHeaderForMsg()}");
              else if (!CookieContainerBase.CheckPrefixes(uri, name, host, path, isSecure))
                CookieContainerBase._log.Trace($"Check prefixes fail! url = {url}{formatHeaderForMsg()}");
              else
                headers1.Add((ICookieItem) new CookieItem(host, path, name, str1, expiry, !string.IsNullOrWhiteSpace(host) && host[0] == '.', isSecure, isHttpOnly, expiry == DateTime.MinValue, sameSite, priority));
            }
          }
        }

        string formatHeaderForMsg() => " header = " + header;
      }
    }
    catch (Exception ex)
    {
      CookieContainerBase._log.Debug<Exception>(ex);
    }
    return (IEnumerable<ICookieItem>) headers1;
  }

  protected static bool CheckName(string name)
  {
    return string.IsNullOrWhiteSpace(name) || !name.Intersect<char>((IEnumerable<char>) CookieContainerBase._illegalNameCharacters).Any<char>();
  }

  protected static bool CheckValue(string value, bool fromHttp)
  {
    return !fromHttp || string.IsNullOrWhiteSpace(value) || !value.Intersect<char>((IEnumerable<char>) CookieContainerBase._illegalValueCharacters).Any<char>();
  }

  protected static bool CheckDomain(Uri uri, ref string host)
  {
    try
    {
      string lowerInvariant = uri.Host.ToLowerInvariant();
      bool requireHostMatch;
      string baseDomain = CookieContainerBase.GetBaseDomain(lowerInvariant, out requireHostMatch);
      if (!string.IsNullOrWhiteSpace(host))
      {
        if (host.Length > 1 && host.StartsWith("."))
          host = host.Substring(1);
        host = host.ToLowerInvariant();
        if (requireHostMatch)
          return lowerInvariant.Equals(host, StringComparison.OrdinalIgnoreCase);
        if (!host.CheckSubDomain(baseDomain) || !lowerInvariant.CheckSubDomain(host))
          return false;
        host = "." + host;
        return true;
      }
      host = lowerInvariant;
      return true;
    }
    catch (Exception ex)
    {
      CookieContainerBase._log.Trace(ex, "Error in CheckDomain");
    }
    return false;
  }

  protected static bool CheckPath(Uri uri, ref string path)
  {
    try
    {
      if (string.IsNullOrWhiteSpace(path) || !path.StartsWith("/"))
      {
        path = uri.AbsolutePath;
        if (string.IsNullOrWhiteSpace(path))
        {
          path = "/";
        }
        else
        {
          int num = path.LastIndexOf('/');
          if (num >= 0)
            path = path.Substring(0, num + 1);
        }
      }
      return !path.Contains<char>('\t');
    }
    catch (Exception ex)
    {
      CookieContainerBase._log.Trace(ex, "Error in CheckPath");
    }
    return false;
  }

  protected static bool CheckPrefixes(
    Uri uri,
    string name,
    string host,
    string path,
    bool isSecure)
  {
    try
    {
      bool flag1 = uri.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase);
      int num = name.StartsWith("__Secure-", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
      bool flag2 = name.StartsWith("__Host-", StringComparison.OrdinalIgnoreCase);
      return num == 0 && !flag2 || flag1 && isSecure && (!flag2 || !host.StartsWith(".") && path.Equals("/"));
    }
    catch (Exception ex)
    {
      CookieContainerBase._log.Trace(ex, "Error in CheckPath");
    }
    return false;
  }

  protected static string GetWwwNormalized(string host)
  {
    return host.StartsWith("www.") ? host : "www." + host;
  }

  protected static string UnescapeXmlSymbols(string text)
  {
    return string.IsNullOrWhiteSpace(text) ? text : text.Replace("&amp;", "&").Replace("&apos;", "'").Replace("&quot;", "\"").Replace("&lt;", "<").Replace("&gt;", ">");
  }

  public static string GetBaseDomain(string host)
  {
    bool requireHostMatch;
    return CookieContainerBase._cacheDomains.GetOrAdd(host, (Func<string, CookieContainerBase.CachedDomain>) (h => new CookieContainerBase.CachedDomain()
    {
      Domain = CookieContainerBase.GetBaseDomainInternal(h, out requireHostMatch),
      RequireHostMatch = requireHostMatch
    })).Domain;
  }

  protected static string GetBaseDomain(string host, out bool requireHostMatch)
  {
    bool requireHostMatch1;
    CookieContainerBase.CachedDomain orAdd = CookieContainerBase._cacheDomains.GetOrAdd(host, (Func<string, CookieContainerBase.CachedDomain>) (h => new CookieContainerBase.CachedDomain()
    {
      Domain = CookieContainerBase.GetBaseDomainInternal(h, out requireHostMatch1),
      RequireHostMatch = requireHostMatch1
    }));
    requireHostMatch = orAdd.RequireHostMatch;
    return orAdd.Domain;
  }

  private static string GetBaseDomainInternal(string host, out bool requireHostMatch)
  {
    requireHostMatch = true;
    if (string.IsNullOrWhiteSpace(host))
      return string.Empty;
    bool flag = host.LastOrDefault<char>() == '.';
    if (flag)
      host = host.Substring(0, host.Length - 1);
    if (string.IsNullOrWhiteSpace(host) || host == "." || host.LastOrDefault<char>() == '.')
      return string.Empty;
    if (IPAddress.TryParse(host, out IPAddress _) || host.All<char>((Func<char, bool>) (x => x != '.')))
      return host;
    host = host.ToLowerInvariant();
    List<string> stringList = new List<string>();
    stringList.AddRange((IEnumerable<string>) TldPatterns.Exact);
    stringList.AddRange((IEnumerable<string>) TldPatterns.Under);
    stringList.AddRange((IEnumerable<string>) TldPatterns.Excluded);
    string str1 = "";
    foreach (string domain in stringList)
    {
      if (host.CheckSubDomain(domain) && domain.Length > str1.Length)
        str1 = domain;
    }
    if (string.IsNullOrWhiteSpace(str1))
      str1 = ((IEnumerable<string>) host.Split('.')).LastOrDefault<string>();
    if (string.IsNullOrWhiteSpace(str1))
      return host;
    string[] strArray1 = str1.Split('.');
    string[] strArray2 = host.Split('.');
    int num = strArray1.Length + 1;
    string str2 = "";
    for (int index = strArray2.Length - num; index < strArray2.Length; ++index)
    {
      if (str2.Length > 0)
        str2 += ".";
      str2 += strArray2[index];
    }
    requireHostMatch = strArray2.Length == 1;
    if (flag)
      str2 += ".";
    return str2.ToLowerInvariant();
  }

  protected virtual void OnImportCookie(CookieContainerEventArgs e)
  {
    if (this.IgnoreEvents)
      return;
    EventHandler<CookieContainerEventArgs> importCookie = this.ImportCookie;
    if (importCookie == null)
      return;
    importCookie((object) this, e);
  }

  protected virtual void OnExportCookie(CookieContainerEventArgs e)
  {
    if (this.IgnoreEvents)
      return;
    EventHandler<CookieContainerEventArgs> exportCookie = this.ExportCookie;
    if (exportCookie == null)
      return;
    exportCookie((object) this, e);
  }

  protected virtual void OnClearCookie(string doaminFilter)
  {
    if (this.IgnoreEvents)
      return;
    Action<string> clearCookie = this.ClearCookie;
    if (clearCookie == null)
      return;
    clearCookie(doaminFilter);
  }

  protected virtual void OnRemoveCookie(CookieContainerEventArgs e)
  {
    if (this.IgnoreEvents)
      return;
    EventHandler<CookieContainerEventArgs> removeCookie = this.RemoveCookie;
    if (removeCookie == null)
      return;
    removeCookie((object) this, e);
  }

  protected class CachedDomain
  {
    public string Domain { get; set; }

    public bool RequireHostMatch { get; set; }
  }
}
