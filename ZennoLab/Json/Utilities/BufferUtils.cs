// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Utilities.BufferUtils
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.ZennoLab.Json.Utilities;

internal static class BufferUtils
{
  public static char[] RentBuffer(IArrayPool<char> bufferPool, int minSize)
  {
    return bufferPool == null ? new char[minSize] : bufferPool.Rent(minSize);
  }

  public static void ReturnBuffer(IArrayPool<char> bufferPool, char[] buffer)
  {
    bufferPool?.Return(buffer);
  }

  public static char[] EnsureBufferSize(IArrayPool<char> bufferPool, int size, char[] buffer)
  {
    if (bufferPool == null)
      return new char[size];
    if (buffer != null)
      bufferPool.Return(buffer);
    return bufferPool.Rent(size);
  }
}
