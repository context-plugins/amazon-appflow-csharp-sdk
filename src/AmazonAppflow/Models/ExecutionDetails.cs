using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record ExecutionDetails
{
    /// <summary>
    /// Describes the details of the most recent flow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mostRecentExecutionMessage")]
    public string? MostRecentExecutionMessage { get; init; }

    /// <summary>
    /// Specifies the time of the most recent flow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mostRecentExecutionTime")]
    public DateTimeOffset? MostRecentExecutionTime { get; init; }

    /// <summary>
    /// Specifies the status of the most recent flow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mostRecentExecutionStatus")]
    public MostRecentExecutionStatus? MostRecentExecutionStatus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
