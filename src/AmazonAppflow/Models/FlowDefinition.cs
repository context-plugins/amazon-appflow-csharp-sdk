using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record FlowDefinition
{
    /// <summary>
    /// The flow's Amazon Resource Name (ARN).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flowArn")]
    public string? FlowArn { get; init; }

    /// <summary>
    /// A user-entered description of the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The specified name of the flow. Spaces are not allowed. Use underscores (_) or hyphens (-) only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flowName")]
    public string? FlowName { get; init; }

    /// <summary>
    /// Indicates the current status of the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flowStatus")]
    public FlowStatus? FlowStatus { get; init; }

    /// <summary>
    /// Specifies the source connector type, such as Salesforce, Amazon S3, Amplitude, and so on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceConnectorType")]
    public SourceConnectorType? SourceConnectorType { get; init; }

    /// <summary>
    /// The label of the source connector in the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceConnectorLabel")]
    public string? SourceConnectorLabel { get; init; }

    /// <summary>
    /// Specifies the destination connector type, such as Salesforce, Amazon S3, Amplitude, and so on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationConnectorType")]
    public DestinationConnectorType? DestinationConnectorType { get; init; }

    /// <summary>
    /// The label of the destination connector in the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationConnectorLabel")]
    public string? DestinationConnectorLabel { get; init; }

    /// <summary>
    /// Specifies the type of flow trigger. This can be OnDemand, Scheduled, or Event.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("triggerType")]
    public TriggerType? TriggerType { get; init; }

    /// <summary>
    /// Specifies when the flow was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// Specifies when the flow was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedAt")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    /// <summary>
    /// The ARN of the user who created the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; init; }

    /// <summary>
    /// Specifies the account user name that most recently updated the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedBy")]
    public string? LastUpdatedBy { get; init; }

    /// <summary>
    /// The tags used to organize, track, or control access for your flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastRunExecutionDetails")]
    public ExecutionDetails? LastRunExecutionDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FlowDefinition? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FlowArn.ValueEquals(other.FlowArn)
            && Description.ValueEquals(other.Description)
            && FlowName.ValueEquals(other.FlowName)
            && FlowStatus.ValueEquals(other.FlowStatus)
            && SourceConnectorType.ValueEquals(other.SourceConnectorType)
            && SourceConnectorLabel.ValueEquals(other.SourceConnectorLabel)
            && DestinationConnectorType.ValueEquals(other.DestinationConnectorType)
            && DestinationConnectorLabel.ValueEquals(other.DestinationConnectorLabel)
            && TriggerType.ValueEquals(other.TriggerType)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && LastUpdatedBy.ValueEquals(other.LastUpdatedBy)
            && Tags.ValueEquals(other.Tags)
            && LastRunExecutionDetails.ValueEquals(other.LastRunExecutionDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FlowArn);
        hash.AddValue(Description);
        hash.AddValue(FlowName);
        hash.AddValue(FlowStatus);
        hash.AddValue(SourceConnectorType);
        hash.AddValue(SourceConnectorLabel);
        hash.AddValue(DestinationConnectorType);
        hash.AddValue(DestinationConnectorLabel);
        hash.AddValue(TriggerType);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(CreatedBy);
        hash.AddValue(LastUpdatedBy);
        hash.AddValue(Tags);
        hash.AddValue(LastRunExecutionDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
