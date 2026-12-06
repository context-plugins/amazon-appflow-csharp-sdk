using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record SalesforceDestinationProperties
{
    /// <summary>
    /// The object specified in the Salesforce flow destination.
    /// </summary>
    [JsonPropertyName("object")]
    public required string Object
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the field that Amazon AppFlow uses as an ID when performing a write operation such as update or delete.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idFieldNames")]
    public IReadOnlyList<string>? IdFieldNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorHandlingConfig")]
    public ErrorHandlingConfig? ErrorHandlingConfig { get; init; }

    /// <summary>
    /// This specifies the type of write operation to be performed in Salesforce. When the value is UPSERT, then idFieldNames is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("writeOperationType")]
    public WriteOperationTypeSalesforceDestinationProperties? WriteOperationType { get; init; }

    /// <summary>
    /// Specifies which Salesforce API is used by Amazon AppFlow when your flow transfers data to Salesforce. AUTOMATIC The default. Amazon AppFlow selects which API to use based on the number of records that your flow transfers to Salesforce. If your flow transfers fewer than 1,000 records, Amazon AppFlow uses Salesforce REST API. If your flow transfers 1,000 records or more, Amazon AppFlow uses Salesforce Bulk API 2.0. Each of these Salesforce APIs structures data differently. If Amazon AppFlow selects the API automatically, be aware that, for recurring flows, the data output might vary from one flo
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataTransferApi")]
    public DataTransferApiSalesforceDestinationProperties? DataTransferApi { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SalesforceDestinationProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && IdFieldNames.ValueEquals(other.IdFieldNames)
            && ErrorHandlingConfig.ValueEquals(other.ErrorHandlingConfig)
            && WriteOperationType.ValueEquals(other.WriteOperationType)
            && DataTransferApi.ValueEquals(other.DataTransferApi)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(IdFieldNames);
        hash.AddValue(ErrorHandlingConfig);
        hash.AddValue(WriteOperationType);
        hash.AddValue(DataTransferApi);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
