// Decompiled with JetBrains decompiler
// Type: Global.AForge.Imaging.Filters.Blur
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.AForge.Imaging.Filters;

public sealed class Blur : Convolution
{
  public Blur()
    : base(new int[5, 5]
    {
      {
        1,
        2,
        3,
        2,
        1
      },
      {
        2,
        4,
        5,
        4,
        2
      },
      {
        3,
        5,
        6,
        5,
        3
      },
      {
        2,
        4,
        5,
        4,
        2
      },
      {
        1,
        2,
        3,
        2,
        1
      }
    })
  {
  }
}
