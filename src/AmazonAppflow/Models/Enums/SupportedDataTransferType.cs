using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SupportedDataTransferType>))]
public sealed class SupportedDataTransferType : OpenStringEnum<SupportedDataTransferType>
{
    private SupportedDataTransferType(string value) : base(value)
    {
    }

    public static readonly SupportedDataTransferType Record = new("RECORD");

    public static readonly SupportedDataTransferType File = new("FILE");

    public TResult Match<TResult>(Func<TResult> onRecord, Func<TResult> onFile, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Record => onRecord(),
            _ when this == File => onFile(),
            _ => otherwise(Value)
        };

    public void Match(Action onRecord, Action onFile, Action<string> otherwise)
    {
        if (this == Record) onRecord();
        else if (this == File) onFile();
        else otherwise(Value);
    }
}
