// Decompiled with JetBrains decompiler
// Type: Global.WinApi.Advapi32
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Runtime.InteropServices;

#nullable disable
namespace Global.WinApi;

public class Advapi32
{
  private const string dllname = "advapi32.dll";

  [DllImport("advapi32.dll", SetLastError = true)]
  public static extern uint GetSecurityInfo(
    IntPtr handle,
    SE_OBJECT_TYPE ObjectType,
    SecurityInformation SecurityInfo,
    out IntPtr pSidOwner,
    out IntPtr pSidGroup,
    out IntPtr pDacl,
    out IntPtr pSacl,
    out SECURITY_DESCRIPTOR pSecurityDescriptor);

  [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
  public static extern uint SetSecurityInfo(
    IntPtr handle,
    SE_OBJECT_TYPE objectType,
    SecurityInformation securityInformation,
    IntPtr owner,
    IntPtr group,
    IntPtr dacl,
    IntPtr sacl);

  [DllImport("advapi32.dll", SetLastError = true)]
  public static extern bool ConvertSecurityDescriptorToStringSecurityDescriptor(
    IntPtr SecurityDescriptor,
    uint RequestedStringSDRevision,
    SecurityInformation SecurityInformation,
    out IntPtr StringSecurityDescriptor,
    out uint StringSecurityDescriptorLen);

  [DllImport("advapi32.dll", SetLastError = true)]
  public static extern bool ConvertStringSecurityDescriptorToSecurityDescriptor(
    string StringSecurityDescriptor,
    uint StringSDRevision,
    out IntPtr SecurityDescriptor,
    IntPtr SecurityDescriptorSize);
}
