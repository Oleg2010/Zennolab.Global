// Decompiled with JetBrains decompiler
// Type: Global.NtfsHelpers.IO.FileStreamType
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.NtfsHelpers.IO;

public enum FileStreamType
{
  Unknown,
  Data,
  ExtendedAttributes,
  SecurityData,
  AlternateDataStream,
  Link,
  PropertyData,
  ObjectId,
  ReparseData,
  SparseBlock,
  TransactionData,
}
