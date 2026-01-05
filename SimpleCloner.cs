// Decompiled with JetBrains decompiler
// Type: Global.SimpleCloner
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

#nullable disable
namespace Global;

public class SimpleCloner
{
  public static object Clone(object input)
  {
    BinaryFormatter binaryFormatter = new BinaryFormatter();
    MemoryStream serializationStream = new MemoryStream();
    binaryFormatter.Serialize((Stream) serializationStream, input);
    serializationStream.Position = 0L;
    return binaryFormatter.Deserialize((Stream) serializationStream);
  }
}
