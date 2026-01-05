// Decompiled with JetBrains decompiler
// Type: Global.FileRegistration.FileRegistrationHelper
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Microsoft.Win32;
using NLog;
using System;
using System.Runtime.InteropServices;
using System.Text;

#nullable disable
namespace Global.FileRegistration;

public class FileRegistrationHelper
{
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();

  [DllImport("Shell32.dll", CharSet = CharSet.Auto, SetLastError = true)]
  private static extern void SHChangeNotify(
    uint wEventId,
    uint uFlags,
    IntPtr dwItem1,
    IntPtr dwItem2);

  [DllImport("Kernel32.dll")]
  private static extern uint GetShortPathName(
    string lpszLongPath,
    [Out] StringBuilder lpszShortPath,
    uint cchBuffer);

  private static string ToShortPathName(string longName)
  {
    StringBuilder lpszShortPath = new StringBuilder(1000);
    uint capacity = (uint) lpszShortPath.Capacity;
    int shortPathName = (int) FileRegistrationHelper.GetShortPathName(longName, lpszShortPath, capacity);
    return lpszShortPath.ToString();
  }

  public static bool IsAssociated(
    string extension,
    string progId = null,
    string application = null,
    string icon = null)
  {
    try
    {
      using (RegistryKey registryKey1 = Registry.ClassesRoot.OpenSubKey(extension, false))
      {
        if (progId == null)
          return registryKey1 != null;
        if (registryKey1 == null)
          return false;
        string str1 = registryKey1.GetValue("") as string;
        if (application == null)
          return str1 == progId;
        if (str1 != progId)
          return false;
        using (RegistryKey registryKey2 = Registry.ClassesRoot.OpenSubKey(progId))
        {
          if (registryKey2 == null)
            return false;
          RegistryKey registryKey3 = registryKey2.OpenSubKey("Shell\\Open\\Command");
          if (registryKey3 == null || !(registryKey3.GetValue("") is string str2) || !str2.StartsWith(application) || registryKey2.OpenSubKey("Shell\\Edit\\Command") == null || !(registryKey3.GetValue("") is string str3) || !str3.StartsWith(application))
            return false;
          if (icon != null)
          {
            RegistryKey registryKey4 = registryKey2.OpenSubKey("DefaultIcon");
            if (registryKey4 == null || !(registryKey4.GetValue("") is string str4))
              return false;
            if (!str4.StartsWith(icon))
              return false;
          }
        }
      }
    }
    catch (Exception ex)
    {
      FileRegistrationHelper._log.DebugException(nameof (IsAssociated), ex);
      return false;
    }
    return true;
  }

  public static bool Associate(
    string extension,
    string progID,
    string description,
    string icon,
    string application,
    bool refreshIcons = true)
  {
    try
    {
      Registry.ClassesRoot.CreateSubKey(extension)?.SetValue("", (object) progID);
      if (!string.IsNullOrEmpty(progID))
      {
        using (RegistryKey subKey1 = Registry.ClassesRoot.CreateSubKey(progID))
        {
          if (description != null && subKey1 != null)
            subKey1.SetValue("", (object) description);
          if (icon != null && subKey1 != null)
            subKey1.CreateSubKey("DefaultIcon")?.SetValue("", (object) icon);
          if (application != null)
          {
            if (subKey1 != null)
            {
              subKey1.CreateSubKey("Shell\\Open\\Command")?.SetValue("", (object) (application + " \"%1\""));
              subKey1.CreateSubKey("Shell\\Edit\\Command")?.SetValue("", (object) (application + " \"%1\""));
              RegistryKey subKey2 = subKey1.CreateSubKey("DefaultIcon");
              if (subKey2 != null)
              {
                if (!string.IsNullOrWhiteSpace(icon))
                  subKey2.SetValue("", (object) icon);
              }
            }
          }
        }
      }
      if (refreshIcons)
        FileRegistrationHelper.SHChangeNotify(134217728U /*0x08000000*/, 0U, IntPtr.Zero, IntPtr.Zero);
      return true;
    }
    catch (Exception ex)
    {
      FileRegistrationHelper._log.Debug(ex, nameof (Associate));
      return false;
    }
  }

  public static bool Deassociate(string extension)
  {
    try
    {
      RegistryKey subKey = Registry.ClassesRoot.CreateSubKey(extension);
      if (subKey == null)
        return true;
      string subkey = subKey.GetValue("") as string;
      Registry.ClassesRoot.DeleteSubKeyTree(extension);
      if (subkey != null)
        Registry.ClassesRoot.DeleteSubKeyTree(subkey);
      FileRegistrationHelper.SHChangeNotify(134217728U /*0x08000000*/, 0U, IntPtr.Zero, IntPtr.Zero);
      return true;
    }
    catch (Exception ex)
    {
      FileRegistrationHelper._log.Debug(ex, nameof (Deassociate));
      return false;
    }
  }

  public static void RefreshIcons()
  {
    try
    {
      FileRegistrationHelper.SHChangeNotify(134217728U /*0x08000000*/, 0U, IntPtr.Zero, IntPtr.Zero);
    }
    catch (Exception ex)
    {
      FileRegistrationHelper._log.Debug(ex, "Failed to update icons in explorer.exe");
    }
  }

  public static void SetEnvironmentVariable(string varName, string value)
  {
    try
    {
      Environment.SetEnvironmentVariable(varName, value, EnvironmentVariableTarget.User);
    }
    catch (Exception ex)
    {
      FileRegistrationHelper._log.Debug(ex, "SetPathToTaskRunner error");
    }
  }
}
