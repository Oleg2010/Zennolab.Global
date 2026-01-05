// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Converters.XCommentWrapper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Xml.Linq;

#nullable disable
namespace Global.ZennoLab.Json.Converters;

internal class XCommentWrapper(XComment text) : XObjectWrapper((XObject) text)
{
  private XComment Text => (XComment) this.WrappedNode;

  public override string Value
  {
    get => this.Text.Value;
    set => this.Text.Value = value;
  }

  public override IXmlNode ParentNode
  {
    get
    {
      return this.Text.Parent == null ? (IXmlNode) null : XContainerWrapper.WrapNode((XObject) this.Text.Parent);
    }
  }
}
