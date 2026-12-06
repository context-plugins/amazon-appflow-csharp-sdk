using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// Specifies which Salesforce API is used by Amazon AppFlow when your flow transfers data to Salesforce. AUTOMATIC The default. Amazon AppFlow selects which API to use based on the number of records that your flow transfers to Salesforce. If your flow transfers fewer than 1,000 records, Amazon AppFlow uses Salesforce REST API. If your flow transfers 1,000 records or more, Amazon AppFlow uses Salesforce Bulk API 2.0. Each of these Salesforce APIs structures data differently. If Amazon AppFlow selects the API automatically, be aware that, for recurring flows, the data output might vary from one flo
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataTransferApiSalesforceDestinationProperties>))]
public sealed class DataTransferApiSalesforceDestinationProperties : OpenStringEnum<DataTransferApiSalesforceDestinationProperties>
{
    private DataTransferApiSalesforceDestinationProperties(string value) : base(value)
    {
    }

    public static readonly DataTransferApiSalesforceDestinationProperties Automatic = new("AUTOMATIC");

    public static readonly DataTransferApiSalesforceDestinationProperties Bulkv2 = new("BULKV2");

    public static readonly DataTransferApiSalesforceDestinationProperties RestSync = new("REST_SYNC");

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
