using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record CancelFlowExecutionsRequest
{
    /// <summary>
    /// The name of a flow with active runs that you want to cancel.
    /// </summary>
    [JsonPropertyName("flowName")]
    public required string FlowName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of each active run to cancel. These runs must belong to the flow you specify in your request. If you omit this parameter, your request ends all active runs that belong to the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionIds")]
    public IReadOnlyList<string>? ExecutionIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CancelFlowExecutionsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FlowName.ValueEquals(other.FlowName)
            && ExecutionIds.ValueEquals(other.ExecutionIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FlowName);
        hash.AddValue(ExecutionIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
