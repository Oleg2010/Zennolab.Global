// Decompiled with JetBrains decompiler
// Type: Global.Config.CommonConfig
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Globalization;

#nullable disable
namespace Global.Config;

public class CommonConfig
{
  public static CommonConfig Instance = new CommonConfig()
  {
    ProductCulture = "ru-RU",
    ProductUICulture = "ru",
    ProductLocale = "ru-RU",
    ProductVersion = "9.9.1",
    ProductVariant = "ZennoPoster Pro",
    ProductSuffix = "V7",
    Manufacturer = "ZennoLab",
    BuildId = "|22-08-2025 12-02",
    BuildDate = DateTime.ParseExact("22-08-2025", "dd-MM-yyyy", (IFormatProvider) CultureInfo.InvariantCulture)
  };

  public string ProductVersion { get; set; }

  public string ProductLocale { get; set; }

  public string ProductCulture { get; set; }

  public string ProductUICulture { get; set; }

  public string ProductName { get; set; }

  public string ProductVariant { get; set; }

  public string ProductSuffix { get; set; }

  public string Manufacturer { get; set; }

  public DateTime BuildDate { get; set; }

  public string BuildId { get; set; }
}
