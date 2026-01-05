// Decompiled with JetBrains decompiler
// Type: Global.Fake.FakeLocalVariable
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using ZennoLab.InterfacesLibrary.ProjectModel;
using ZennoLab.InterfacesLibrary.ProjectModel.Enums;

#nullable disable
namespace Global.Fake;

[Serializable]
public class FakeLocalVariable : MarshalByRefObject, ILocalVariable
{
  public string Name { get; set; }

  public string Value { get; set; }

  public string Comment { get; set; }

  public VariableGroupTypeV4 Group { get; set; }
}
