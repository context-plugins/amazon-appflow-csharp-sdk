using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record ListFlowsResponse
{
    /// <summary>
    /// The list of flows associated with your account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flows")]
    public IReadOnlyList<FlowDefinition>? Flows { get; init; }

    /// <summary>
    /// The pagination token for next page of data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListFlowsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Flows.ValueEquals(other.Flows)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Flows);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
