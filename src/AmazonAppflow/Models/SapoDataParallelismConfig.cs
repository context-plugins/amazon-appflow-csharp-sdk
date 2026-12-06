using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record SapoDataParallelismConfig
{
    /// <summary>
    /// The maximum number of processes that Amazon AppFlow runs at the same time when it retrieves your data from your SAP application.
    /// </summary>
    [JsonPropertyName("maxParallelism")]
    public required int MaxParallelism { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
