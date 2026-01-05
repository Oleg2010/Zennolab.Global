// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Linq.JPropertyDescriptor
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.ComponentModel;

#nullable disable
namespace Global.ZennoLab.Json.Linq;

public class JPropertyDescriptor(string name) : PropertyDescriptor(name, (Attribute[]) null)
{
  private static JObject CastInstance(object instance) => (JObject) instance;

  public override bool CanResetValue(object component) => false;

  public override object GetValue(object component)
  {
    return (object) JPropertyDescriptor.CastInstance(component)[this.Name];
  }

  public override void ResetValue(object component)
  {
  }

  public override void SetValue(object component, object value)
  {
    JToken jtoken1 = value is JToken jtoken2 ? jtoken2 : (JToken) new JValue(value);
    JPropertyDescriptor.CastInstance(component)[this.Name] = jtoken1;
  }

  public override bool ShouldSerializeValue(object component) => false;

  public override Type ComponentType => typeof (JObject);

  public override bool IsReadOnly => false;

  public override Type PropertyType => typeof (object);

  protected override int NameHashCode => base.NameHashCode;
}
