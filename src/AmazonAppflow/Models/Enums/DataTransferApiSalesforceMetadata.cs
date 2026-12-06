using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<DataTransferApiSalesforceMetadata>))]
public sealed class DataTransferApiSalesforceMetadata : OpenStringEnum<DataTransferApiSalesforceMetadata>
{
    private DataTransferApiSalesforceMetadata(string value) : base(value)
    {
    }

    public static readonly DataTransferApiSalesforceMetadata Automatic = new("AUTOMATIC");

    public static readonly DataTransferApiSalesforceMetadata Bulkv2 = new("BULKV2");

    public static readonly DataTransferApiSalesforceMetadata RestSync = new("REST_SYNC");

    public TResult Match<TResult>(Func<TResult> onAutomatic,
        Func<TResult> onBulkv2,
        Func<TResult> onRestSync,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Automatic => onAutomatic(),
            _ when this == Bulkv2 => onBulkv2(),
            _ when this == RestSync => onRestSync(),
            _ => otherwise(Value)
        };

    public void Match(Action onAutomatic, Action onBulkv2, Action onRestSync, Action<string> otherwise)
    {
        if (this == Automatic) onAutomatic();
        else if (this == Bulkv2) onBulkv2();
        else if (this == RestSync) onRestSync();
        else otherwise(Value);
    }
}
