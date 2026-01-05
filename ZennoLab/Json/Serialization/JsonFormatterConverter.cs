// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Serialization.JsonFormatterConverter
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Linq;
using Global.ZennoLab.Json.Utilities;
using System;
using System.Globalization;
using System.Runtime.Serialization;

#nullable disable
namespace Global.ZennoLab.Json.Serialization;

internal class JsonFormatterConverter : IFormatterConverter
{
  private readonly JsonSerializerInternalReader _reader;
  private readonly JsonISerializableContract _contract;
  private readonly JsonProperty _member;

  public JsonFormatterConverter(
    JsonSerializerInternalReader reader,
    JsonISerializableContract contract,
    JsonProperty member)
  {
    ValidationUtils.ArgumentNotNull((object) reader, nameof (reader));
    ValidationUtils.ArgumentNotNull((object) contract, nameof (contract));
    this._reader = reader;
    this._contract = contract;
    this._member = member;
  }

  private T GetTokenValue<T>(object value)
  {
    ValidationUtils.ArgumentNotNull(value, nameof (value));
    return (T) System.Convert.ChangeType(((JValue) value).Value, typeof (T), (IFormatProvider) CultureInfo.InvariantCulture);
  }

  public object Convert(object value, Type type)
  {
    ValidationUtils.ArgumentNotNull(value, nameof (value));
    if (!(value is JToken token))
      throw new ArgumentException("Value is not a JToken.", nameof (value));
    return this._reader.CreateISerializableItem(token, type, this._contract, this._member);
  }

  public object Convert(object value, TypeCode typeCode)
  {
    ValidationUtils.ArgumentNotNull(value, nameof (value));
    if (value is JValue jvalue)
      value = jvalue.Value;
    return System.Convert.ChangeType(value, typeCode, (IFormatProvider) CultureInfo.InvariantCulture);
  }

  public bool ToBoolean(object value) => this.GetTokenValue<bool>(value);

  public byte ToByte(object value) => this.GetTokenValue<byte>(value);

  public char ToChar(object value) => this.GetTokenValue<char>(value);

  public DateTime ToDateTime(object value) => this.GetTokenValue<DateTime>(value);

  public Decimal ToDecimal(object value) => this.GetTokenValue<Decimal>(value);

  public double ToDouble(object value) => this.GetTokenValue<double>(value);

  public short ToInt16(object value) => this.GetTokenValue<short>(value);

  public int ToInt32(object value) => this.GetTokenValue<int>(value);

  public long ToInt64(object value) => this.GetTokenValue<long>(value);

  public sbyte ToSByte(object value) => this.GetTokenValue<sbyte>(value);

  public float ToSingle(object value) => this.GetTokenValue<float>(value);

  public string ToString(object value) => this.GetTokenValue<string>(value);

  public ushort ToUInt16(object value) => this.GetTokenValue<ushort>(value);

  public uint ToUInt32(object value) => this.GetTokenValue<uint>(value);

  public ulong ToUInt64(object value) => this.GetTokenValue<ulong>(value);
}
