// Decompiled with JetBrains decompiler
// Type: Global.Browser.CookieParser
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

#nullable disable
namespace Global.Browser;

public class CookieParser
{
  public static string ParseCookiesNetscape(string data, string domainsFilterRgex)
  {
    StringBuilder stringBuilder = new StringBuilder(2048 /*0x0800*/);
    Regex regex = string.IsNullOrWhiteSpace(domainsFilterRgex) ? (Regex) null : new Regex(domainsFilterRgex);
    string str = data;
    string[] separator = new string[1]
    {
      Environment.NewLine
    };
    foreach (string cookie in str.Split(separator, StringSplitOptions.RemoveEmptyEntries))
    {
      CookieItem cookieItem = CookieItem.FromString(cookie);
      if (regex == null || regex != null && regex.IsMatch(cookieItem.Host))
        stringBuilder.AppendLine(cookieItem.ToString());
    }
    return stringBuilder.ToString();
  }

  public static string ExportCookiesNetscape(string data, string domainsFilterRgex)
  {
    StringBuilder stringBuilder = new StringBuilder(2048 /*0x0800*/);
    Regex regex = string.IsNullOrWhiteSpace(domainsFilterRgex) ? (Regex) null : new Regex(domainsFilterRgex);
    string str = data;
    string[] separator = new string[1]
    {
      Environment.NewLine
    };
    foreach (string cookie in str.Split(separator, StringSplitOptions.RemoveEmptyEntries))
    {
      CookieItem cookieItem = CookieItem.FromString(cookie);
      if (regex == null || regex != null && regex.IsMatch(cookieItem.Host))
        stringBuilder.AppendLine(cookieItem.ToString());
    }
    return stringBuilder.ToString();
  }

  public static string ParseCookiesJson(string data, string domainsFilterRgex)
  {
    StringBuilder stringBuilder = new StringBuilder(2048 /*0x0800*/);
    Regex regex = string.IsNullOrWhiteSpace(domainsFilterRgex) ? (Regex) null : new Regex(domainsFilterRgex);
    foreach (CookieParser.CookieJsonObj cookieJsonObj in JsonConvert.DeserializeObject<CookieParser.CookieJsonObj[]>(data))
    {
      if (regex == null || regex != null && regex.IsMatch(cookieJsonObj.domain))
        stringBuilder.AppendLine(cookieJsonObj.ToString());
    }
    return stringBuilder.ToString();
  }

  public static string ExportCookiesJson(string data, string domainsFilterRgex)
  {
    Regex regex = string.IsNullOrWhiteSpace(domainsFilterRgex) ? (Regex) null : new Regex(domainsFilterRgex);
    List<CookieParser.CookieJsonObj> cookieJsonObjList = new List<CookieParser.CookieJsonObj>();
    string[] strArray = data.Split(new string[1]
    {
      Environment.NewLine
    }, StringSplitOptions.RemoveEmptyEntries);
    int num = 1;
    foreach (string cookie in strArray)
    {
      CookieItem cookieItem = CookieItem.FromString(cookie);
      if (regex == null || regex != null && regex.IsMatch(cookieItem.Host))
      {
        CookieParser.CookieJsonObj cookieJsonObj = new CookieParser.CookieJsonObj()
        {
          domain = cookieItem.Host,
          expirationDate = new double?(TimeUtils.ToSecondsSinceEpoch(cookieItem.Expiry)),
          hostOnly = new bool?(cookieItem.IsDomain),
          httpOnly = new bool?(cookieItem.IsHttpOnly),
          name = cookieItem.Name,
          path = cookieItem.Path,
          sameSite = cookieItem.SameSite,
          secure = new bool?(cookieItem.IsSecure),
          session = new bool?(cookieItem.IsSession),
          value = cookieItem.Value,
          id = new int?(num)
        };
        cookieJsonObjList.Add(cookieJsonObj);
      }
    }
    return JsonConvert.SerializeObject((object) cookieJsonObjList.ToArray(), Formatting.Indented);
  }

  private class CookieJsonObj
  {
    public string domain { get; set; }

    public double? expirationDate { get; set; }

    public bool? hostOnly { get; set; }

    public bool? httpOnly { get; set; }

    public string name { get; set; }

    public string path { get; set; }

    public string sameSite { get; set; }

    public bool? secure { get; set; }

    public bool? session { get; set; }

    public string storeId { get; set; }

    public string value { get; set; }

    public int? id { get; set; }

    public override string ToString()
    {
      double? expirationDate;
      string str1;
      if (!this.expirationDate.HasValue)
      {
        str1 = (string) null;
      }
      else
      {
        expirationDate = this.expirationDate;
        double num = 0.0;
        DateTime dateTime;
        if (!(expirationDate.GetValueOrDefault() >= num & expirationDate.HasValue))
        {
          dateTime = DateTime.MinValue;
        }
        else
        {
          expirationDate = this.expirationDate;
          dateTime = TimeUtils.FromSecondsSinceEpoch(expirationDate.Value);
        }
        str1 = dateTime.ToString((IFormatProvider) CultureInfo.InvariantCulture).ToUpper();
      }
      string str2 = str1;
      string str3 = "Unspecified";
      string sameSite1 = this.sameSite;
      if ((sameSite1 != null ? (sameSite1.Contains("lax") ? 1 : 0) : 0) != 0)
        str3 = "Lax";
      string sameSite2 = this.sameSite;
      if ((sameSite2 != null ? (sameSite2.Contains("strict") ? 1 : 0) : 0) != 0)
        str3 = "Strict";
      string[] strArray = new string[20];
      strArray[0] = this.domain;
      strArray[1] = "\t";
      strArray[2] = (!string.IsNullOrWhiteSpace(this.domain)).ToString((IFormatProvider) CultureInfo.InvariantCulture).ToUpper();
      strArray[3] = "\t";
      strArray[4] = this.path;
      strArray[5] = "\t";
      bool? secure = this.secure;
      ref bool? local1 = ref secure;
      bool flag;
      string str4;
      if (!local1.HasValue)
      {
        str4 = (string) null;
      }
      else
      {
        flag = local1.GetValueOrDefault();
        str4 = flag.ToString((IFormatProvider) CultureInfo.InvariantCulture).ToUpper();
      }
      if (str4 == null)
        str4 = "FALSE";
      strArray[6] = str4;
      strArray[7] = "\t";
      strArray[8] = str2;
      strArray[9] = "\t";
      strArray[10] = this.name;
      strArray[11] = "\t";
      strArray[12] = this.value;
      strArray[13] = "\t";
      bool? httpOnly = this.httpOnly;
      ref bool? local2 = ref httpOnly;
      string str5;
      if (!local2.HasValue)
      {
        str5 = (string) null;
      }
      else
      {
        flag = local2.GetValueOrDefault();
        str5 = flag.ToString((IFormatProvider) CultureInfo.InvariantCulture).ToUpper();
      }
      if (str5 == null)
        str5 = "FALSE";
      strArray[14] = str5;
      strArray[15] = "\t";
      expirationDate = this.expirationDate;
      int num1;
      if (expirationDate.HasValue)
      {
        expirationDate = this.expirationDate;
        double num2 = 0.01;
        num1 = expirationDate.GetValueOrDefault() < num2 & expirationDate.HasValue ? 1 : 0;
      }
      else
        num1 = 1;
      flag = num1 != 0;
      strArray[16 /*0x10*/] = flag.ToString((IFormatProvider) CultureInfo.InvariantCulture).ToUpper();
      strArray[17] = "\t";
      strArray[18] = str3;
      strArray[19] = "\tMedium";
      return string.Concat(strArray);
    }

    public string ToJson() => JsonConvert.SerializeObject((object) this);
  }
}
