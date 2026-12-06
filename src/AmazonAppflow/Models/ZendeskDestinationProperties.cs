using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record ZendeskDestinationProperties
{
    /// <summary>
    /// The object specified in the Zendesk flow destination.
    /// </summary>
    [JsonPropertyName("object")]
    public required string Object
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idFieldNames")]
    public IReadOnlyList<string>? IdFieldNames { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorHandlingConfig")]
    public ErrorHandlingConfig? ErrorHandlingConfig { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("writeOperationType")]
    public WriteOperationTypeVariantDwroqw? WriteOperationType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ZendeskDestinationProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && IdFieldNames.ValueEquals(other.IdFieldNames)
            && ErrorHandlingConfig.ValueEquals(other.ErrorHandlingConfig)
            && WriteOperationType.ValueEquals(other.WriteOperationType)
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
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
