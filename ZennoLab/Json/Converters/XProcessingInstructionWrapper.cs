// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Converters.XProcessingInstructionWrapper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.Xml.Linq;

#nullable disable
namespace Global.ZennoLab.Json.Converters;

internal class XProcessingInstructionWrapper(XProcessingInstruction processingInstruction) : 
  XObjectWrapper((XObject) processingInstruction)
{
  private XProcessingInstruction ProcessingInstruction => (XProcessingInstruction) this.WrappedNode;

  public override string LocalName => this.ProcessingInstruction.Target;

  public override string Value
  {
    get => this.ProcessingInstruction.Data;
    set => this.ProcessingInstruction.Data = value;
  }
}
