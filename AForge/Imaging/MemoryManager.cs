// Decompiled with JetBrains decompiler
// Type: Global.AForge.Imaging.MemoryManager
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.AForge.Imaging;

public class MemoryManager
{
  private static int _maximumCacheSize = 3;
  private static int _currentCacheSize = 0;
  private static int _busyBlocks = 0;
  private static int _cachedMemory = 0;
  private static int _maxSizeToCache = 20971520 /*0x01400000*/;
  private static int _minSizeToCache = 10240;
  private static List<MemoryManager.CacheBlock> _memoryBlocks = new List<MemoryManager.CacheBlock>();

  public static int MaximumCacheSize
  {
    get
    {
      lock (MemoryManager._memoryBlocks)
        return MemoryManager._maximumCacheSize;
    }
    set
    {
      lock (MemoryManager._memoryBlocks)
        MemoryManager._maximumCacheSize = Math.Max(0, Math.Min(10, value));
    }
  }

  public static int CurrentCacheSize
  {
    get
    {
      lock (MemoryManager._memoryBlocks)
        return MemoryManager._currentCacheSize;
    }
  }

  public static int BusyMemoryBlocks
  {
    get
    {
      lock (MemoryManager._memoryBlocks)
        return MemoryManager._busyBlocks;
    }
  }

  public static int FreeMemoryBlocks
  {
    get
    {
      lock (MemoryManager._memoryBlocks)
        return MemoryManager._currentCacheSize - MemoryManager._busyBlocks;
    }
  }

  public static int CachedMemory
  {
    get
    {
      lock (MemoryManager._memoryBlocks)
        return MemoryManager._cachedMemory;
    }
  }

  public static int MaxSizeToCache
  {
    get => MemoryManager._maxSizeToCache;
    set => MemoryManager._maxSizeToCache = value;
  }

  public static int MinSizeToCache
  {
    get => MemoryManager._minSizeToCache;
    set => MemoryManager._minSizeToCache = value;
  }

  private MemoryManager()
  {
  }

  public static IntPtr Alloc(int size)
  {
    lock (MemoryManager._memoryBlocks)
    {
      if (MemoryManager._busyBlocks >= MemoryManager._maximumCacheSize || size > MemoryManager._maxSizeToCache || size < MemoryManager._minSizeToCache)
        return Marshal.AllocHGlobal(size);
      if (MemoryManager._currentCacheSize == MemoryManager._busyBlocks)
      {
        IntPtr memoryBlock = Marshal.AllocHGlobal(size);
        MemoryManager._memoryBlocks.Add(new MemoryManager.CacheBlock(memoryBlock, size));
        ++MemoryManager._busyBlocks;
        ++MemoryManager._currentCacheSize;
        MemoryManager._cachedMemory += size;
        return memoryBlock;
      }
      for (int index = 0; index < MemoryManager._currentCacheSize; ++index)
      {
        MemoryManager.CacheBlock memoryBlock = MemoryManager._memoryBlocks[index];
        if (memoryBlock.Free && memoryBlock.Size >= size)
        {
          memoryBlock.Free = false;
          ++MemoryManager._busyBlocks;
          return memoryBlock.MemoryBlock;
        }
      }
      for (int index = 0; index < MemoryManager._currentCacheSize; ++index)
      {
        MemoryManager.CacheBlock memoryBlock1 = MemoryManager._memoryBlocks[index];
        if (memoryBlock1.Free)
        {
          Marshal.FreeHGlobal(memoryBlock1.MemoryBlock);
          MemoryManager._memoryBlocks.RemoveAt(index);
          --MemoryManager._currentCacheSize;
          MemoryManager._cachedMemory -= memoryBlock1.Size;
          IntPtr memoryBlock2 = Marshal.AllocHGlobal(size);
          MemoryManager._memoryBlocks.Add(new MemoryManager.CacheBlock(memoryBlock2, size));
          ++MemoryManager._busyBlocks;
          ++MemoryManager._currentCacheSize;
          MemoryManager._cachedMemory += size;
          return memoryBlock2;
        }
      }
      return IntPtr.Zero;
    }
  }

  public static void Free(IntPtr pointer)
  {
    lock (MemoryManager._memoryBlocks)
    {
      for (int index = 0; index < MemoryManager._currentCacheSize; ++index)
      {
        if (MemoryManager._memoryBlocks[index].MemoryBlock == pointer)
        {
          MemoryManager._memoryBlocks[index].Free = true;
          --MemoryManager._busyBlocks;
          return;
        }
      }
      Marshal.FreeHGlobal(pointer);
    }
  }

  public static int FreeUnusedMemory()
  {
    lock (MemoryManager._memoryBlocks)
    {
      int num = 0;
      for (int index = MemoryManager._currentCacheSize - 1; index >= 0; --index)
      {
        if (MemoryManager._memoryBlocks[index].Free)
        {
          Marshal.FreeHGlobal(MemoryManager._memoryBlocks[index].MemoryBlock);
          MemoryManager._cachedMemory -= MemoryManager._memoryBlocks[index].Size;
          MemoryManager._memoryBlocks.RemoveAt(index);
          ++num;
        }
      }
      MemoryManager._currentCacheSize -= num;
      return num;
    }
  }

  private class CacheBlock
  {
    public IntPtr MemoryBlock;
    public int Size;
    public bool Free;

    public CacheBlock(IntPtr memoryBlock, int size)
    {
      this.MemoryBlock = memoryBlock;
      this.Size = size;
      this.Free = false;
    }
  }
}
