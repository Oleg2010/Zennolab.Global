// Decompiled with JetBrains decompiler
// Type: Global.SpecialClass.Cloner
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

#nullable disable
namespace Global.SpecialClass;

[Serializable]
public class Cloner
{
  public static Bitmap Clone(Bitmap source)
  {
    if (source == null)
      return (Bitmap) null;
    int width = source.Width;
    int height = source.Height;
    Bitmap bitmap = new Bitmap(width, height);
    Graphics graphics = Graphics.FromImage((Image) bitmap);
    graphics.DrawImage((Image) source, 0, 0, width, height);
    graphics.Dispose();
    return bitmap;
  }

  public static Image Clone(Image source)
  {
    return source == null ? (Image) null : (Image) Cloner.Clone(new Bitmap(source));
  }

  public static Point[] Clone(Point[] source)
  {
    if (source == null)
      return (Point[]) null;
    Point[] pointArray = new Point[source.Length];
    for (int index = 0; index < pointArray.Length; ++index)
      pointArray[index] = new Point(source[index].X, source[index].Y);
    return pointArray;
  }

  public static int[] Clone(int[] source)
  {
    if (source == null)
      return (int[]) null;
    int[] numArray = new int[source.Length];
    for (int index = 0; index < numArray.Length; ++index)
      numArray[index] = source[index];
    return numArray;
  }

  public static List<object> Clone(List<object> source)
  {
    if (source == null)
      return (List<object>) null;
    BinaryFormatter binaryFormatter = new BinaryFormatter();
    MemoryStream serializationStream = new MemoryStream();
    binaryFormatter.Serialize((Stream) serializationStream, (object) source);
    serializationStream.Position = 0L;
    return (List<object>) binaryFormatter.Deserialize((Stream) serializationStream);
  }
}
