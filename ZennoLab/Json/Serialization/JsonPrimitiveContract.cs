// Decompiled with JetBrains decompiler
// Type: Global.ZennoLab.Json.Serialization.JsonPrimitiveContract
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using Global.ZennoLab.Json.Utilities;
using System;
using System.Collections.Generic;

#nullable disable
namespace Global.ZennoLab.Json.Serialization;

public class JsonPrimitiveContract : JsonContract
{
  private static readonly Dictionary<Type, ReadType> _readTypeMap = new Dictionary<Type, ReadType>()
  {
    [typeof (byte[])] = ReadType.ReadAsBytes,
    [typeof (byte)] = ReadType.ReadAsInt32,
    [typeof (short)] = ReadType.ReadAsInt32,
    [typeof (int)] = ReadType.ReadAsInt32,
    [typeof (Decimal)] = ReadType.ReadAsDecimal,
    [typeof (bool)] = ReadType.ReadAsBoolean,
    [typeof (string)] = ReadType.ReadAsString,
    [typeof (DateTime)] = ReadType.ReadAsDateTime,
    [typeof (DateTimeOffset)] = ReadType.ReadAsDateTimeOffset,
    [typeof (float)] = ReadType.ReadAsDouble,
    [typeof (double)] = ReadType.ReadAsDouble
  };

  internal PrimitiveTypeCode TypeCode { get; set; }

  public JsonPrimitiveContract(Type underlyingType)
    : base(underlyingType)
  {
    this.ContractType = JsonContractType.Primitive;
    this.TypeCode = ConvertUtils.GetTypeCode(underlyingType);
    this.IsReadOnlyOrFixedSize = true;
    ReadType readType;
    if (!JsonPrimitiveContract._readTypeMap.TryGetValue(this.NonNullableUnderlyingType, out readType))
      return;
    this.InternalReadType = readType;
  }
}
