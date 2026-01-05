// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Serialization.CamelCasePropertyNamesContractResolver
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Utilities;

#nullable disable
namespace Global.ZennoLab.Json.Serialization;

public class CamelCasePropertyNamesContractResolver : DefaultContractResolver
{
  public CamelCasePropertyNamesContractResolver()
    : base(true)
  {
  }

  protected override string ResolvePropertyName(string propertyName)
  {
    return StringUtils.ToCamelCase(propertyName);
  }
}
