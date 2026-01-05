// Decompiled with JetBrains decompiler
// Type: Global.Fake.FakeLocalVariables
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using ZennoLab.InterfacesLibrary.ProjectModel;
using ZennoLab.InterfacesLibrary.ProjectModel.Collections;
using ZennoLab.InterfacesLibrary.ProjectModel.Enums;

#nullable disable
namespace Global.Fake;

[Serializable]
public class FakeLocalVariables : 
  MarshalByRefObject,
  ILocalVariables,
  IEnumerable<KeyValuePair<string, ILocalVariable>>,
  IEnumerable
{
  private BindingList<FakeLocalVariable> _list = new BindingList<FakeLocalVariable>();

  public ILocalVariable this[string variableName]
  {
    get
    {
      return (ILocalVariable) this._list.First<FakeLocalVariable>((Func<FakeLocalVariable, bool>) (q => q.Name == variableName));
    }
  }

  public IEnumerable<string> Keys
  {
    get
    {
      return (IEnumerable<string>) this._list.Select<FakeLocalVariable, string>((Func<FakeLocalVariable, string>) (o => o.Name)).ToList<string>();
    }
  }

  public FakeLocalVariable AddVariable(string variableName)
  {
    FakeLocalVariable fakeLocalVariable = new FakeLocalVariable()
    {
      Name = variableName,
      Group = VariableGroupTypeV4.UserDefined
    };
    this._list.Add(fakeLocalVariable);
    return fakeLocalVariable;
  }

  public void RemoveVariable(string variableName)
  {
    foreach (FakeLocalVariable fakeLocalVariable in this._list.Where<FakeLocalVariable>((Func<FakeLocalVariable, bool>) (q => q.Name == variableName)).ToArray<FakeLocalVariable>())
      this._list.Remove(fakeLocalVariable);
  }

  public BindingList<FakeLocalVariable> DataSource => this._list;

  public void SaveVariables(string path)
  {
    using (StringWriter stringWriter = new StringWriter())
    {
      new XmlSerializer(this._list.GetType()).Serialize((TextWriter) stringWriter, (object) this._list);
      File.WriteAllText(path, stringWriter.ToString());
    }
  }

  public void LoadVariables(string path)
  {
    using (StringReader stringReader = new StringReader(File.ReadAllText(path)))
      this._list = (BindingList<FakeLocalVariable>) new XmlSerializer(this._list.GetType()).Deserialize((TextReader) stringReader);
  }

  public IEnumerator<KeyValuePair<string, ILocalVariable>> GetEnumerator()
  {
    return this._list.Select<FakeLocalVariable, KeyValuePair<string, ILocalVariable>>((Func<FakeLocalVariable, KeyValuePair<string, ILocalVariable>>) (o => new KeyValuePair<string, ILocalVariable>(o.Name, (ILocalVariable) o))).GetEnumerator();
  }

  IEnumerator IEnumerable.GetEnumerator() => (IEnumerator) this.GetEnumerator();
}
