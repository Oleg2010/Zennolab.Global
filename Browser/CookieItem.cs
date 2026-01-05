// Decompiled with JetBrains decompiler
// Type: Global.Browser.CookieItem
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json;
using System;
using System.Globalization;
using System.Runtime.Serialization;
using ZennoLab.InterfacesLibrary.ProjectModel;

#nullable disable
namespace Global.Browser;

[DataContract]
public class CookieItem : ICookieItem
{
  private const string KSAMESITELAX = "Lax";
  private const string KSAMESITESTRICT = "Strict";
  private const string KSAMESITENONE = "None";
  private const string KSAMESITEUNSPECIFIED = "Unspecified";
  private const string KPRIORITYLOW = "Low";
  private const string KPRIORITYMEDIUM = "Medium";
  private const string KPRIORITYHIGH = "High";
  public const string DefaultSameSite = "Unspecified";
  public const string DefaultPriority = "Medium";

  public CookieItem(string host, string path, string name, string value, DateTime expiry)
    : this(host, path, name, value, expiry, true, false, false, false, "Unspecified", "Medium")
  {
  }

  [JsonConstructor]
  public CookieItem(
    string host,
    string path,
    string name,
    string value,
    DateTime expiry,
    bool isDomain,
    bool isSecure,
    bool isHttpOnly,
    bool isSession,
    string sameSite,
    string priority)
  {
    this.Host = host;
    this.Path = path;
    this.Name = name;
    this.Value = value;
    this.Expiry = expiry;
    this.IsDomain = isDomain;
    this.IsSecure = isSecure;
    this.IsHttpOnly = isHttpOnly;
    this.IsSession = isSession;
    this.SameSite = CookieItem.ParseSameSite(sameSite);
    this.Priority = CookieItem.ParsePriority(priority);
    this.NormalizedHost = (this.Host.StartsWith(".") ? this.Host.Substring(1) : this.Host).ToLowerInvariant();
  }

  public void RefreshFlas(bool isSecure, bool isHttpOnly)
  {
    this.IsSecure = isSecure;
    this.IsHttpOnly = isHttpOnly;
  }

  [DataMember]
  public string Host { get; protected set; }

  [DataMember]
  public string Path { get; protected set; }

  [DataMember]
  public string Name { get; protected set; }

  [DataMember]
  public string Value { get; protected set; }

  [DataMember]
  public DateTime Expiry { get; protected set; }

  [DataMember]
  public bool IsDomain { get; protected set; }

  [DataMember]
  public bool IsSecure { get; protected set; }

  [DataMember]
  public bool IsHttpOnly { get; protected set; }

  [DataMember]
  public bool IsSession { get; protected set; }

  [DataMember]
  public string NormalizedHost { get; protected set; }

  [DataMember]
  public string SameSite { get; protected set; }

  [DataMember]
  public string Priority { get; protected set; }

  public override string ToString()
  {
    return $"{this.Host}\t{this.IsDomain.ToString((IFormatProvider) CultureInfo.InvariantCulture).ToUpper()}\t{this.Path}\t{this.IsSecure.ToString((IFormatProvider) CultureInfo.InvariantCulture).ToUpper()}\t{this.Expiry.ToString((IFormatProvider) CultureInfo.InvariantCulture).ToUpper()}\t{this.Name}\t{this.Value}\t{this.IsHttpOnly.ToString((IFormatProvider) CultureInfo.InvariantCulture).ToUpper()}\t{this.IsSession.ToString((IFormatProvider) CultureInfo.InvariantCulture).ToUpper()}\t{this.SameSite}\t{this.Priority}";
  }

  public static CookieItem FromString(string cookie)
  {
    string[] strArray = cookie.Split('\t');
    bool boolean1 = Convert.ToBoolean(strArray[1]);
    bool boolean2 = Convert.ToBoolean(strArray[3]);
    bool flag1 = false;
    bool flag2 = false;
    if (strArray.Length > 7)
    {
      flag2 = Convert.ToBoolean(strArray[7]);
      flag1 = Convert.ToBoolean(strArray[8]);
    }
    DateTime result;
    if (!DateTime.TryParse(strArray[4], (IFormatProvider) CultureInfo.InvariantCulture, DateTimeStyles.None, out result))
    {
      try
      {
        double time = Math.Min(2000000000.0, Convert.ToDouble(strArray[4]));
        result = time >= 0.0 ? TimeUtils.FromSecondsSinceEpoch(time) : DateTime.MinValue;
      }
      catch
      {
        result = DateTime.MinValue;
      }
    }
    string host = strArray[0];
    string str1 = strArray[2];
    string str2 = strArray[5];
    string str3 = strArray[6];
    string str4 = "Unspecified";
    if (strArray.Length > 9)
      str4 = strArray[9];
    string str5 = "Medium";
    if (strArray.Length > 10)
      str5 = strArray[10];
    string path = str1;
    string name = str2;
    string str6 = str3;
    DateTime expiry = result;
    int num1 = boolean1 ? 1 : 0;
    int num2 = boolean2 ? 1 : 0;
    int num3 = flag2 ? 1 : 0;
    int num4 = flag1 ? 1 : 0;
    string sameSite = str4;
    string priority = str5;
    return new CookieItem(host, path, name, str6, expiry, num1 != 0, num2 != 0, num3 != 0, num4 != 0, sameSite, priority);
  }

  public string ToXml()
  {
    return $"<cookie key=\"{this.Host},{this.Path},{this.Name}\" v=\"0\" expire=\"{this.Expiry:R}\">\r\n        <{this.Name}>{this.Value}</{this.Name}>\r\n    </cookie>";
  }

  private static string ParseSameSite(string value)
  {
    return string.IsNullOrEmpty(value) || !string.Equals(value, "Unspecified", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "None", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "Lax", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "Strict", StringComparison.OrdinalIgnoreCase) ? "Unspecified" : value;
  }

  private static string ParsePriority(string value)
  {
    return string.IsNullOrEmpty(value) || !string.Equals(value, "Medium", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "High", StringComparison.OrdinalIgnoreCase) && !string.Equals(value, "Low", StringComparison.OrdinalIgnoreCase) ? "Medium" : value;
  }
}
