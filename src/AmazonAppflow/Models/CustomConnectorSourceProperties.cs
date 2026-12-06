using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record CustomConnectorSourceProperties
{
    /// <summary>
    /// The entity specified in the custom connector as a source in the flow.
    /// </summary>
    [JsonPropertyName("entityName")]
    public required string EntityName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Custom properties that are required to use the custom connector as a source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customProperties")]
    public IReadOnlyDictionary<string, string>? CustomProperties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataTransferApi")]
    public DataTransferApi? DataTransferApi { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CustomConnectorSourceProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EntityName.ValueEquals(other.EntityName)
            && CustomProperties.ValueEquals(other.CustomProperties)
            && DataTransferApi.ValueEquals(other.DataTransferApi)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EntityName);
        hash.AddValue(CustomProperties);
        hash.AddValue(DataTransferApi);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
