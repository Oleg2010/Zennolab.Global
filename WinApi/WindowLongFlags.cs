// Decompiled with JetBrains decompiler
// Type: Global.WinApi.WindowLongFlags
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

#nullable disable
namespace Global.WinApi;

public enum WindowLongFlags
{
  GWL_USERDATA = -21, // 0xFFFFFFEB
  GWL_EXSTYLE = -20, // 0xFFFFFFEC
  GWL_STYLE = -16, // 0xFFFFFFF0
  GWL_ID = -12, // 0xFFFFFFF4
  GWLP_HWNDPARENT = -8, // 0xFFFFFFF8
  GWLP_HINSTANCE = -6, // 0xFFFFFFFA
  GWL_WNDPROC = -4, // 0xFFFFFFFC
  DWLP_MSGRESULT = 0,
  DWLP_DLGPROC = 4,
  DWLP_USER = 8,
}
