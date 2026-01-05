// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.JsonSerializerSettings
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Serialization;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters;

#nullable disable
namespace Global.ZennoLab.Json;

public class JsonSerializerSettings
{
  internal const ReferenceLoopHandling DEFAULT_REFERENCE_LOOP_HANDLING = ReferenceLoopHandling.Error;
  internal const MissingMemberHandling DEFAULT_MISSING_MEMBER_HANDLING = MissingMemberHandling.Ignore;
  internal const NullValueHandling DEFAULT_NULL_VALUE_HANDLING = NullValueHandling.Include;
  internal const DefaultValueHandling DEFAULT_DEFAULT_VALUE_HANDLING = DefaultValueHandling.Include;
  internal const ObjectCreationHandling DEFAULT_OBJECT_CREATION_HANDLING = ObjectCreationHandling.Auto;
  internal const PreserveReferencesHandling DEFAULT_PRESERVE_REFERENCES_HANDLING = PreserveReferencesHandling.None;
  internal const ConstructorHandling DEFAULT_CONSTRUCTOR_HANDLING = ConstructorHandling.Default;
  internal const TypeNameHandling DEFAULT_TYPE_NAME_HANDLING = TypeNameHandling.None;
  internal const MetadataPropertyHandling DEFAULT_METADATA_PROPERTY_HANDLING = MetadataPropertyHandling.Default;
  internal const FormatterAssemblyStyle DEFAULT_TYPE_NAME_ASSEMBLY_FORMAT = FormatterAssemblyStyle.Simple;
  internal static readonly StreamingContext DefaultContext = new StreamingContext();
  internal const Formatting DEFAULT_FORMATTING = Formatting.None;
  internal const DateFormatHandling DEFAULT_DATE_FORMAT_HANDLING = DateFormatHandling.IsoDateFormat;
  internal const DateTimeZoneHandling DEFAULT_DATE_TIME_ZONE_HANDLING = DateTimeZoneHandling.RoundtripKind;
  internal const DateParseHandling DEFAULT_DATE_PARSE_HANDLING = DateParseHandling.DateTime;
  internal const FloatParseHandling DEFAULT_FLOAT_PARSE_HANDLING = FloatParseHandling.Double;
  internal const FloatFormatHandling DEFAULT_FLOAT_FORMAT_HANDLING = FloatFormatHandling.String;
  internal const StringEscapeHandling DEFAULT_STRING_ESCAPE_HANDLING = StringEscapeHandling.Default;
  internal const FormatterAssemblyStyle DEFAULT_FORMATTER_ASSEMBLY_STYLE = FormatterAssemblyStyle.Simple;
  internal static readonly CultureInfo DefaultCulture = CultureInfo.InvariantCulture;
  internal const bool DEFAULT_CHECK_ADDITIONAL_CONTENT = false;
  internal const string DEFAULT_DATE_FORMAT_STRING = "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFFK";
  internal Formatting? _formatting;
  internal DateFormatHandling? _dateFormatHandling;
  internal DateTimeZoneHandling? _dateTimeZoneHandling;
  internal DateParseHandling? _dateParseHandling;
  internal FloatFormatHandling? _floatFormatHandling;
  internal FloatParseHandling? _floatParseHandling;
  internal StringEscapeHandling? _stringEscapeHandling;
  internal CultureInfo _culture;
  internal bool? _checkAdditionalContent;
  internal int? _maxDepth;
  internal bool _maxDepthSet;
  internal string _dateFormatString;
  internal bool _dateFormatStringSet;
  internal FormatterAssemblyStyle? _typeNameAssemblyFormat;
  internal DefaultValueHandling? _defaultValueHandling;
  internal PreserveReferencesHandling? _preserveReferencesHandling;
  internal NullValueHandling? _nullValueHandling;
  internal ObjectCreationHandling? _objectCreationHandling;
  internal MissingMemberHandling? _missingMemberHandling;
  internal ReferenceLoopHandling? _referenceLoopHandling;
  internal StreamingContext? _context;
  internal ConstructorHandling? _constructorHandling;
  internal TypeNameHandling? _typeNameHandling;
  internal MetadataPropertyHandling? _metadataPropertyHandling;

  public ReferenceLoopHandling ReferenceLoopHandling
  {
    get => this._referenceLoopHandling.GetValueOrDefault();
    set => this._referenceLoopHandling = new ReferenceLoopHandling?(value);
  }

  public MissingMemberHandling MissingMemberHandling
  {
    get => this._missingMemberHandling.GetValueOrDefault();
    set => this._missingMemberHandling = new MissingMemberHandling?(value);
  }

  public ObjectCreationHandling ObjectCreationHandling
  {
    get => this._objectCreationHandling.GetValueOrDefault();
    set => this._objectCreationHandling = new ObjectCreationHandling?(value);
  }

  public NullValueHandling NullValueHandling
  {
    get => this._nullValueHandling.GetValueOrDefault();
    set => this._nullValueHandling = new NullValueHandling?(value);
  }

  public DefaultValueHandling DefaultValueHandling
  {
    get => this._defaultValueHandling.GetValueOrDefault();
    set => this._defaultValueHandling = new DefaultValueHandling?(value);
  }

  public IList<JsonConverter> Converters { get; set; }

  public PreserveReferencesHandling PreserveReferencesHandling
  {
    get => this._preserveReferencesHandling.GetValueOrDefault();
    set => this._preserveReferencesHandling = new PreserveReferencesHandling?(value);
  }

  public TypeNameHandling TypeNameHandling
  {
    get => this._typeNameHandling.GetValueOrDefault();
    set => this._typeNameHandling = new TypeNameHandling?(value);
  }

  public MetadataPropertyHandling MetadataPropertyHandling
  {
    get => this._metadataPropertyHandling.GetValueOrDefault();
    set => this._metadataPropertyHandling = new MetadataPropertyHandling?(value);
  }

  public FormatterAssemblyStyle TypeNameAssemblyFormat
  {
    get => this._typeNameAssemblyFormat.GetValueOrDefault();
    set => this._typeNameAssemblyFormat = new FormatterAssemblyStyle?(value);
  }

  public ConstructorHandling ConstructorHandling
  {
    get => this._constructorHandling.GetValueOrDefault();
    set => this._constructorHandling = new ConstructorHandling?(value);
  }

  public IContractResolver ContractResolver { get; set; }

  public IEqualityComparer EqualityComparer { get; set; }

  [Obsolete("ReferenceResolver property is obsolete. Use the ReferenceResolverProvider property to set the IReferenceResolver: settings.ReferenceResolverProvider = () => resolver")]
  public IReferenceResolver ReferenceResolver
  {
    get
    {
      return this.ReferenceResolverProvider == null ? (IReferenceResolver) null : this.ReferenceResolverProvider();
    }
    set
    {
      this.ReferenceResolverProvider = value != null ? (Func<IReferenceResolver>) (() => value) : (Func<IReferenceResolver>) null;
    }
  }

  public Func<IReferenceResolver> ReferenceResolverProvider { get; set; }

  public ITraceWriter TraceWriter { get; set; }

  public SerializationBinder Binder { get; set; }

  public EventHandler<ErrorEventArgs> Error { get; set; }

  public StreamingContext Context
  {
    get => this._context ?? JsonSerializerSettings.DefaultContext;
    set => this._context = new StreamingContext?(value);
  }

  public string DateFormatString
  {
    get => this._dateFormatString ?? "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFFK";
    set
    {
      this._dateFormatString = value;
      this._dateFormatStringSet = true;
    }
  }

  public int? MaxDepth
  {
    get => this._maxDepth;
    set
    {
      int? nullable = value;
      int num = 0;
      if (nullable.GetValueOrDefault() <= num & nullable.HasValue)
        throw new ArgumentException("Value must be positive.", nameof (value));
      this._maxDepth = value;
      this._maxDepthSet = true;
    }
  }

  public Formatting Formatting
  {
    get => this._formatting.GetValueOrDefault();
    set => this._formatting = new Formatting?(value);
  }

  public DateFormatHandling DateFormatHandling
  {
    get => this._dateFormatHandling.GetValueOrDefault();
    set => this._dateFormatHandling = new DateFormatHandling?(value);
  }

  public DateTimeZoneHandling DateTimeZoneHandling
  {
    get => this._dateTimeZoneHandling ?? DateTimeZoneHandling.RoundtripKind;
    set => this._dateTimeZoneHandling = new DateTimeZoneHandling?(value);
  }

  public DateParseHandling DateParseHandling
  {
    get => this._dateParseHandling ?? DateParseHandling.DateTime;
    set => this._dateParseHandling = new DateParseHandling?(value);
  }

  public FloatFormatHandling FloatFormatHandling
  {
    get => this._floatFormatHandling.GetValueOrDefault();
    set => this._floatFormatHandling = new FloatFormatHandling?(value);
  }

  public FloatParseHandling FloatParseHandling
  {
    get => this._floatParseHandling.GetValueOrDefault();
    set => this._floatParseHandling = new FloatParseHandling?(value);
  }

  public StringEscapeHandling StringEscapeHandling
  {
    get => this._stringEscapeHandling.GetValueOrDefault();
    set => this._stringEscapeHandling = new StringEscapeHandling?(value);
  }

  public CultureInfo Culture
  {
    get => this._culture ?? JsonSerializerSettings.DefaultCulture;
    set => this._culture = value;
  }

  public bool CheckAdditionalContent
  {
    get => this._checkAdditionalContent.GetValueOrDefault();
    set => this._checkAdditionalContent = new bool?(value);
  }

  public JsonSerializerSettings()
  {
    this.Converters = (IList<JsonConverter>) new List<JsonConverter>();
  }
}
