// Decompiled with JetBrains decompiler
// Type: Global.SettingsManager.Gecko.ZennoDefaultSettingsBase
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Runtime.InteropServices;
using ZennoLab.InterfacesLibrary.Enums.Browser;

#nullable disable
namespace Global.SettingsManager.Gecko;

public class ZennoDefaultSettingsBase
{
  private string _defaultUserAgentHardwareConcurrency;

  public virtual int DefaultIntValue { get; } = 50505;

  public virtual string DefaultUserAgentAppCodeName { get; } = "Mozilla";

  public virtual string DefaultUserAgentAppName { get; } = "Netscape";

  public virtual string DefaultUserAgentAppVersion { get; } = "5.0 (Windows)";

  public virtual string DefaultUserAgentAppMinorVersion { get; } = "0";

  public virtual string DefaultUserAgentBrowserLanguage { get; } = "en-US";

  public virtual string DefaultUserAgentCpuClass { get; } = "";

  public virtual string DefaultUserAgentLanguage { get; } = "";

  public virtual string DefaultUserAgentOsCpu { get; } = "Windows NT 10.0; WOW64";

  public virtual string DefaultUserAgentPlatform { get; } = "Win32";

  public virtual string DefaultUserAgentProduct { get; } = "Gecko";

  public virtual string DefaultUserAgentProductSub { get; } = "20100101";

  public virtual string DefaultUserAgentVendor { get; } = "";

  public virtual string DefaultUserAgentVendorSub { get; } = "";

  public virtual string DefaultUserAgentMaxTouchPoints { get; } = "0";

  public virtual string DefaultUserAgentMsManipulationViewsEnabled { get; } = "false";

  public virtual string DefaultUserAgentMsMaxTouchPoints { get; } = "0";

  public virtual string DefaultUserAgentMsPointerEnabled { get; } = "true";

  public virtual string DefaultUserAgentPointerEnabled { get; } = "true";

  public virtual string DefaultUserAgentWebDriver { get; } = "false";

  public virtual string DefaultUserAgentLanguages { get; } = "en-US,en";

  public virtual string DefaultUserAgentHardwareConcurrency
  {
    get
    {
      if (string.IsNullOrWhiteSpace(this._defaultUserAgentHardwareConcurrency))
      {
        ZennoDefaultSettingsBase.SYSTEM_INFO Info = new ZennoDefaultSettingsBase.SYSTEM_INFO();
        ZennoDefaultSettingsBase.GetSystemInfo(ref Info);
        this._defaultUserAgentHardwareConcurrency = Info.dwNumberOfProcessors.ToString();
      }
      return this._defaultUserAgentHardwareConcurrency;
    }
  }

  public virtual string DefaultUserAgentDeviceMemory { get; } = "8";

  public virtual string DefaultUserAgentBuildId { get; } = "20160601155443";

  public virtual string DefaultUserAgent { get; } = "Mozilla/5.0 (Windows NT 10.0; WOW64; rv:45.0) Gecko/20100101 Firefox/45.0";

  public virtual string DefaultAccept { get; } = "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8";

  public virtual string DefaultAcceptCharset { get; } = "iso-8859-1,*,utf-8";

  public virtual string DefaultAcceptEncoding { get; } = "gzip, deflate";

  public virtual string DefaultAcceptLanguage { get; } = "en-US,en;q=0.5";

  public virtual string DefaultUserAgentDoNotTrack { get; } = "unspecified";

  public virtual int DefaultWindowInnerWidth { get; } = 50505;

  public virtual int DefaultWindowInnerHeight { get; } = 50505;

  public virtual int DefaultWindowOuterWidthShift { get; } = 16 /*0x10*/;

  public virtual int DefaultWindowOuterHeightShift { get; } = 108;

  public virtual int DefaultWindowOuterWidth { get; } = 50505;

  public virtual int DefaultWindowOuterHeight { get; } = 50505;

  public virtual int DefaultWindowScreenX { get; } = -8;

  public virtual int DefaultWindowScreenY { get; } = -8;

  public virtual int DefaultScreenLeft { get; } = 50505;

  public virtual int DefaultScreenTop { get; } = 50505;

  public virtual int DefaultScreenWidth { get; } = 50505;

  public virtual int DefaultScreenHeight { get; } = 50505;

  public virtual int DefaultScreenPixelDepth { get; } = 50505;

  public virtual int DefaultScreenColorDepth { get; } = 50505;

  public virtual int DefaultScreenAvailLeft { get; } = 50505;

  public virtual int DefaultScreenAvailTop { get; } = 50505;

  public virtual int DefaultScreenAvailWidth { get; } = 50505;

  public virtual int DefaultScreenAvailHeight { get; } = 50505;

  public virtual ScreenOrientation DefaultScreenOrientation { get; } = ScreenOrientation.LandscapePrimary;

  public virtual string DefaultAudioContextState { get; } = "";

  public virtual double DefaultAudioBaseLatency { get; } = 0.01;

  public virtual int DefaultAudioMaxChannelCount { get; } = 50505;

  public virtual int DefaultAudioSampleRate { get; } = 50505;

  public virtual double DefaultAudioSmoothingTimeConstant { get; } = 50505.0;

  public virtual string DefaultWebGLRenderer { get; } = "";

  public virtual string DefaultWebGLVendor { get; } = "";

  public virtual string DefaultWebGLVersion { get; } = "";

  public virtual string DefaultWebGLShadingLanguageVersion { get; } = "";

  public virtual string DefaultWebGLUnmaskedRenderer { get; } = "";

  public virtual string DefaultWebGLUnmaskedVendor { get; } = "";

  public virtual string DefaultWebGLAliasedLineWidthRange { get; } = "";

  public virtual string DefaultWebGLAliasedPointSizeRange { get; } = "";

  public virtual string DefaultWebGLAntialiasing { get; } = "";

  public virtual string DefaultWebGLDepthBits { get; } = "";

  public virtual string DefaultWebGLMaxAnisotropy { get; } = "";

  public virtual string DefaultWebGLMaxCombinedTextureImageUnits { get; } = "";

  public virtual string DefaultWebGLMaxCubeMapTextureSize { get; } = "";

  public virtual string DefaultWebGLMaxFragmentUniformVectors { get; } = "";

  public virtual string DefaultWebGLMaxRenderBufferSize { get; } = "";

  public virtual string DefaultWebGLMaxTextureImageUnits { get; } = "";

  public virtual string DefaultWebGLMaxTextureSize { get; } = "";

  public virtual string DefaultWebGLMaxVaryingVectors { get; } = "";

  public virtual string DefaultWebGLMaxVertexAttribs { get; } = "";

  public virtual string DefaultWebGLMaxVertexTextureImageUnits { get; } = "";

  public virtual string DefaultWebGLMaxVertexUniformVectors { get; } = "";

  public virtual string DefaultWebGLMaxViewportDims { get; } = "";

  public virtual string DefaultWebGLSampleBuffers { get; } = "";

  public virtual string DefaultWebGLSamples { get; } = "";

  public virtual string DefaultWebGLStencilBackValueMask { get; } = "";

  public virtual string DefaultWebGLStencilBackWriteMask { get; } = "";

  public virtual string DefaultWebGLStencilValueMask { get; } = "";

  public virtual string DefaultWebGLStencilWriteMask { get; } = "";

  public virtual string DefaultWebGLMaxClientWaitTimeoutWebgl { get; } = "";

  public virtual string DefaultWebGLMaxCombinedFragmentUniformComponents { get; } = "";

  public virtual string DefaultWebGLMaxCombinedUniformBlocks { get; } = "";

  public virtual string DefaultWebGLMaxCombinedVertexUniformComponents { get; } = "";

  public virtual string DefaultWebGLMaxElementIndex { get; } = "";

  public virtual string DefaultWebGLMaxFragmentInputComponents { get; } = "";

  public virtual string DefaultWebGLMaxFragmentUniformBlocks { get; } = "";

  public virtual string DefaultWebGLMaxFragmentUniformComponents { get; } = "";

  public virtual string DefaultWebGLMaxSamples { get; } = "";

  public virtual string DefaultWebGLMaxServerWaitTimeout { get; } = "";

  public virtual string DefaultWebGLMaxTextureLodBias { get; } = "";

  public virtual string DefaultWebGLMaxTransformFeedbackInterleavedComponents { get; } = "";

  public virtual string DefaultWebGLMaxTransformFeedbackSeparateComponents { get; } = "";

  public virtual string DefaultWebGLMaxUniformBufferBindings { get; } = "";

  public virtual string DefaultWebGLMaxVaryingComponents { get; } = "";

  public virtual string DefaultWebGLMaxVertexOutputComponents { get; } = "";

  public virtual string DefaultWebGLMaxVertexUniformBlocks { get; } = "";

  public virtual string DefaultWebGLMaxVertexUniformComponents { get; } = "";

  public virtual string DefaultWebGLUniformBufferOffsetAlignment { get; } = "";

  public virtual string DefaultWebGLSubpixelBits { get; } = "";

  public virtual string DefaultWebGLRedBits { get; } = "";

  public virtual string DefaultWebGLGreenBits { get; } = "";

  public virtual string DefaultWebGLBlueBits { get; } = "";

  public virtual string DefaultWebGLAlphaBits { get; } = "";

  public virtual string DefaultWebGLStencilBits { get; } = "";

  public virtual string DefaultWebGLMaxElementsIndices { get; } = "";

  public virtual string DefaultWebGLMaxElementsVertices { get; } = "";

  public virtual string DefaultWebGLMaxProgramTexelOffset { get; } = "";

  public virtual string DefaultWebGLMaxTransformFeedbackSeparateAttribs { get; } = "";

  public virtual string DefaultWebGLMinProgramTexelOffset { get; } = "";

  public virtual string DefaultWebGLMax3DTextureSize { get; } = "";

  public virtual string DefaultWebGLMaxArrayTextureLayers { get; } = "";

  public virtual string DefaultWebGLMaxUniformBlockSize { get; } = "";

  public virtual string DefaultWebGLVersion2 { get; } = "";

  public virtual string DefaultWebGLShadingLanguageVersion2 { get; } = "";

  public virtual int DefaultWindowSizeWidth { get; } = 992;

  public virtual int DefaultWindowSizeHeight { get; } = 482;

  public virtual string DefaultSpeechVoiceSpeech { get; } = string.Empty;

  [DllImport("kernel32.dll")]
  internal static extern void GetSystemInfo(ref ZennoDefaultSettingsBase.SYSTEM_INFO Info);

  internal struct SYSTEM_INFO
  {
    public int dwOemId;
    public int dwPageSize;
    public IntPtr lpMinimumApplicationAddress;
    public IntPtr lpMaximumApplicationAddress;
    public IntPtr dwActiveProcessorMask;
    public int dwNumberOfProcessors;
    public int dwProcessorType;
    public int dwAllocationGranularity;
    public short wProcessorLevel;
    public short wProcessorRevision;
  }
}
