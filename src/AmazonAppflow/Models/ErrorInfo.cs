using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record ErrorInfo
{
    /// <summary>
    /// Specifies the failure count for the attempted flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("putFailuresCount")]
    public int? PutFailuresCount { get; init; }

    /// <summary>
    /// Specifies the error message that appears if a flow fails.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("executionMessage")]
    public string? ExecutionMessage { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
