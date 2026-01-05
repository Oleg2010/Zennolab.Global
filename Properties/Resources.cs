// Decompiled with JetBrains decompiler
// Type: Global.Properties.Resources
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.Utils.Svg;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

#nullable disable
namespace Global.Properties;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "16.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
internal class Resources
{
  private static ResourceManager resourceMan;
  private static CultureInfo resourceCulture;

  internal Resources()
  {
  }

  [EditorBrowsable(EditorBrowsableState.Advanced)]
  internal static ResourceManager ResourceManager
  {
    get
    {
      if (Global.Properties.Resources.resourceMan == null)
        Global.Properties.Resources.resourceMan = new ResourceManager("Global.Properties.Resources", typeof (Global.Properties.Resources).Assembly);
      return Global.Properties.Resources.resourceMan;
    }
  }

  [EditorBrowsable(EditorBrowsableState.Advanced)]
  internal static CultureInfo Culture
  {
    get => Global.Properties.Resources.resourceCulture;
    set => Global.Properties.Resources.resourceCulture = value;
  }

  internal static SvgImage actionPlugin
  {
    get
    {
      return (SvgImage) Global.Properties.Resources.ResourceManager.GetObject(nameof (actionPlugin), Global.Properties.Resources.resourceCulture);
    }
  }

  internal static Bitmap cancel
  {
    get => (Bitmap) Global.Properties.Resources.ResourceManager.GetObject(nameof (cancel), Global.Properties.Resources.resourceCulture);
  }

  internal static string hddguid
  {
    get => Global.Properties.Resources.ResourceManager.GetString(nameof (hddguid), Global.Properties.Resources.resourceCulture);
  }

  internal static Bitmap help
  {
    get => (Bitmap) Global.Properties.Resources.ResourceManager.GetObject(nameof (help), Global.Properties.Resources.resourceCulture);
  }

  internal static Bitmap loading28
  {
    get
    {
      return (Bitmap) Global.Properties.Resources.ResourceManager.GetObject(nameof (loading28), Global.Properties.Resources.resourceCulture);
    }
  }

  internal static Bitmap loading34
  {
    get
    {
      return (Bitmap) Global.Properties.Resources.ResourceManager.GetObject(nameof (loading34), Global.Properties.Resources.resourceCulture);
    }
  }

  internal static Bitmap loading5
  {
    get
    {
      return (Bitmap) Global.Properties.Resources.ResourceManager.GetObject(nameof (loading5), Global.Properties.Resources.resourceCulture);
    }
  }

  internal static Bitmap logo_pm_zd
  {
    get
    {
      return (Bitmap) Global.Properties.Resources.ResourceManager.GetObject(nameof (logo_pm_zd), Global.Properties.Resources.resourceCulture);
    }
  }

  internal static Bitmap logo_pm7
  {
    get
    {
      return (Bitmap) Global.Properties.Resources.ResourceManager.GetObject(nameof (logo_pm7), Global.Properties.Resources.resourceCulture);
    }
  }

  internal static Bitmap logo_zd
  {
    get
    {
      return (Bitmap) Global.Properties.Resources.ResourceManager.GetObject(nameof (logo_zd), Global.Properties.Resources.resourceCulture);
    }
  }

  internal static Bitmap logo_zp7
  {
    get
    {
      return (Bitmap) Global.Properties.Resources.ResourceManager.GetObject(nameof (logo_zp7), Global.Properties.Resources.resourceCulture);
    }
  }

  internal static Bitmap ok
  {
    get => (Bitmap) Global.Properties.Resources.ResourceManager.GetObject(nameof (ok), Global.Properties.Resources.resourceCulture);
  }

  internal static Bitmap old_email
  {
    get
    {
      return (Bitmap) Global.Properties.Resources.ResourceManager.GetObject(nameof (old_email), Global.Properties.Resources.resourceCulture);
    }
  }

  internal static Bitmap old_zennolab16
  {
    get
    {
      return (Bitmap) Global.Properties.Resources.ResourceManager.GetObject(nameof (old_zennolab16), Global.Properties.Resources.resourceCulture);
    }
  }

  internal static Icon pluginDefaultIcon
  {
    get
    {
      return (Icon) Global.Properties.Resources.ResourceManager.GetObject(nameof (pluginDefaultIcon), Global.Properties.Resources.resourceCulture);
    }
  }

  internal static Icon XtraMessageBoxInfo
  {
    get
    {
      return (Icon) Global.Properties.Resources.ResourceManager.GetObject(nameof (XtraMessageBoxInfo), Global.Properties.Resources.resourceCulture);
    }
  }
}
