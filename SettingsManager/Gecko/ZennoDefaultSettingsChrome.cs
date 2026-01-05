// Decompiled with JetBrains decompiler
// Type: Global.SettingsManager.Gecko.ZennoDefaultSettingsChrome
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.SettingsManager.Gecko;

public class ZennoDefaultSettingsChrome : ZennoDefaultSettingsBase
{
  public override string DefaultUserAgent { get; } = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/84.0.4147.125 Safari/537.36";

  public override string DefaultUserAgentDoNotTrack { get; } = "1";

  public override string DefaultUserAgentAppCodeName { get; } = "Mozilla";

  public override string DefaultUserAgentAppName { get; } = "Netscape";

  public override string DefaultUserAgentAppVersion { get; } = "5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/84.0.4147.125 Safari/537.36";

  public override string DefaultUserAgentPlatform { get; } = "Win32";

  public override string DefaultUserAgentProduct { get; } = "Gecko";

  public override string DefaultUserAgentProductSub { get; } = "20030107";

  public override string DefaultUserAgentVendor { get; } = "Google Inc.";

  public override string DefaultUserAgentVendorSub { get; } = "";

  public override string DefaultUserAgentMaxTouchPoints { get; } = "0";

  public override string DefaultAccept { get; } = "text/html,application/xhtml+xml,application/xml;q=0.9,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.9";

  public override string DefaultAcceptCharset { get; } = "iso-8859-1,*,utf-8";

  public override string DefaultAcceptEncoding { get; } = "gzip";

  public override string DefaultAcceptLanguage { get; } = "en-US,en;q=0.9";

  public override int DefaultWindowScreenX { get; }

  public override int DefaultWindowScreenY { get; }
}
