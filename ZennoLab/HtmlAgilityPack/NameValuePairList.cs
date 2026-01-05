// Decompiled with JetBrains decompiler
// Type: Global.Zennolab.HtmlAgilityPack.NameValuePairList
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Global.Zennolab.HtmlAgilityPack;

internal class NameValuePairList
{
  internal readonly string Text;
  private List<KeyValuePair<string, string>> _allPairs;
  private Dictionary<string, List<KeyValuePair<string, string>>> _pairsWithName;

  internal NameValuePairList()
    : this((string) null)
  {
  }

  internal NameValuePairList(string text)
  {
    this.Text = text;
    this._allPairs = new List<KeyValuePair<string, string>>();
    this._pairsWithName = new Dictionary<string, List<KeyValuePair<string, string>>>();
    this.Parse(text);
  }

  internal static string GetNameValuePairsValue(string text, string name)
  {
    return new NameValuePairList(text).GetNameValuePairValue(name);
  }

  internal List<KeyValuePair<string, string>> GetNameValuePairs(string name)
  {
    if (name == null)
      return this._allPairs;
    return !this._pairsWithName.ContainsKey(name) ? new List<KeyValuePair<string, string>>() : this._pairsWithName[name];
  }

  internal string GetNameValuePairValue(string name)
  {
    List<KeyValuePair<string, string>> keyValuePairList = name != null ? this.GetNameValuePairs(name) : throw new ArgumentNullException();
    return keyValuePairList.Count == 0 ? string.Empty : keyValuePairList[0].Value.Trim();
  }

  private void Parse(string text)
  {
    this._allPairs.Clear();
    this._pairsWithName.Clear();
    if (text == null)
      return;
    string str1 = text;
    char[] chArray = new char[1]{ ';' };
    foreach (string str2 in str1.Split(chArray))
    {
      if (str2.Length != 0)
      {
        string[] strArray = str2.Split(new char[1]{ '=' }, 2);
        if (strArray.Length != 0)
        {
          KeyValuePair<string, string> keyValuePair = new KeyValuePair<string, string>(strArray[0].Trim().ToLower(), strArray.Length < 2 ? "" : strArray[1]);
          this._allPairs.Add(keyValuePair);
          List<KeyValuePair<string, string>> keyValuePairList;
          if (!this._pairsWithName.ContainsKey(keyValuePair.Key))
          {
            keyValuePairList = new List<KeyValuePair<string, string>>();
            this._pairsWithName[keyValuePair.Key] = keyValuePairList;
          }
          else
            keyValuePairList = this._pairsWithName[keyValuePair.Key];
          keyValuePairList.Add(keyValuePair);
        }
      }
    }
  }
}
