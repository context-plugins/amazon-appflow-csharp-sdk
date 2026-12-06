using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record DescribeConnectorsResponse
{
    /// <summary>
    /// The configuration that is applied to the connectors used in the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorConfigurations")]
    public IReadOnlyDictionary<string, ConnectorConfiguration>? ConnectorConfigurations
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Information about the connectors supported in Amazon AppFlow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectors")]
    public IReadOnlyList<ConnectorDetail>? Connectors { get; init; }

    /// <summary>
    /// The pagination token for the next page of data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeConnectorsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConnectorConfigurations.ValueEquals(other.ConnectorConfigurations)
            && Connectors.ValueEquals(other.Connectors)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConnectorConfigurations);
        hash.AddValue(Connectors);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
