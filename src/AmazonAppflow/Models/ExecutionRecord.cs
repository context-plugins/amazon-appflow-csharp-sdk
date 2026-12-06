using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record ExecutionRecord
{
    /// <summary>
    /// Specifies the identifier of the given flow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionId")]
    public string? ExecutionId { get; init; }

    /// <summary>
    /// Specifies the flow run status and whether it is in progress, has completed successfully, or has failed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionStatus")]
    public ExecutionStatus? ExecutionStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionResult")]
    public ExecutionResult? ExecutionResult { get; init; }

    /// <summary>
    /// Specifies the start time of the flow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedAt")]
    public DateTimeOffset? StartedAt { get; init; }

    /// <summary>
    /// Specifies the time of the most recent update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedAt")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    /// <summary>
    /// The timestamp that determines the first new or updated record to be transferred in the flow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataPullStartTime")]
    public DateTimeOffset? DataPullStartTime { get; init; }

    /// <summary>
    /// The timestamp that indicates the last new or updated record to be transferred in the flow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataPullEndTime")]
    public DateTimeOffset? DataPullEndTime { get; init; }

    /// <summary>
    /// Describes the metadata catalog, metadata table, and data partitions that Amazon AppFlow used for the associated flow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadataCatalogDetails")]
    public IReadOnlyList<MetadataCatalogDetail>? MetadataCatalogDetails { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ExecutionRecord? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExecutionId.ValueEquals(other.ExecutionId)
            && ExecutionStatus.ValueEquals(other.ExecutionStatus)
            && ExecutionResult.ValueEquals(other.ExecutionResult)
            && StartedAt.ValueEquals(other.StartedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && DataPullStartTime.ValueEquals(other.DataPullStartTime)
            && DataPullEndTime.ValueEquals(other.DataPullEndTime)
            && MetadataCatalogDetails.ValueEquals(other.MetadataCatalogDetails)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ExecutionId);
        hash.AddValue(ExecutionStatus);
        hash.AddValue(ExecutionResult);
        hash.AddValue(StartedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(DataPullStartTime);
        hash.AddValue(DataPullEndTime);
        hash.AddValue(MetadataCatalogDetails);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
