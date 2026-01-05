// Decompiled with JetBrains decompiler
// Type: Global.WinApi.PAINTSTRUCT
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Drawing;

#nullable disable
namespace Global.WinApi;

public struct PAINTSTRUCT
{
  public IntPtr hdc;
  public int fErase;
  public Rectangle rcPaint;
  public int fRestore;
  public int fIncUpdate;
  public int Reserved1;
  public int Reserved2;
  public int Reserved3;
  public int Reserved4;
  public int Reserved5;
  public int Reserved6;
  public int Reserved7;
  public int Reserved8;
}
