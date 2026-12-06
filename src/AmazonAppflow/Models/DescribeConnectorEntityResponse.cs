using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record DescribeConnectorEntityResponse
{
    /// <summary>
    /// Describes the fields for that connector entity. For example, for an account entity, the fields would be account name, account ID, and so on.
    /// </summary>
    [JsonPropertyName("connectorEntityFields")]
    public required IReadOnlyList<ConnectorEntityField> ConnectorEntityFields
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeConnectorEntityResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConnectorEntityFields.ValueEquals(other.ConnectorEntityFields)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConnectorEntityFields);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
