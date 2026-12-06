using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record CustomConnectorDestinationProperties
{
    /// <summary>
    /// The entity specified in the custom connector as a destination in the flow.
    /// </summary>
    [JsonPropertyName("entityName")]
    public required string EntityName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorHandlingConfig")]
    public ErrorHandlingConfig? ErrorHandlingConfig { get; init; }

    /// <summary>
    /// Specifies the type of write operation to be performed in the custom connector when it's used as destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("writeOperationType")]
    public WriteOperationType? WriteOperationType { get; init; }

    /// <summary>
    /// The name of the field that Amazon AppFlow uses as an ID when performing a write operation such as update, delete, or upsert.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idFieldNames")]
    public IReadOnlyList<string>? IdFieldNames { get; init; }

    /// <summary>
    /// The custom properties that are specific to the connector when it's used as a destination in the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customProperties")]
    public IReadOnlyDictionary<string, string>? CustomProperties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CustomConnectorDestinationProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EntityName.ValueEquals(other.EntityName)
            && ErrorHandlingConfig.ValueEquals(other.ErrorHandlingConfig)
            && WriteOperationType.ValueEquals(other.WriteOperationType)
            && IdFieldNames.ValueEquals(other.IdFieldNames)
            && CustomProperties.ValueEquals(other.CustomProperties)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EntityName);
        hash.AddValue(ErrorHandlingConfig);
        hash.AddValue(WriteOperationType);
        hash.AddValue(IdFieldNames);
        hash.AddValue(CustomProperties);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
