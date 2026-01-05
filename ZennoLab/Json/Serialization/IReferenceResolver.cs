// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Serialization.IReferenceResolver
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.ZennoLab.Json.Serialization;

public interface IReferenceResolver
{
  object ResolveReference(object context, string reference);

  string GetReference(object context, object value);

  bool IsReferenced(object context, object value);

  void AddReference(object context, string reference, object value);
}
