using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record ListFlowsRequest
{
    /// <summary>
    /// Specifies the maximum number of items that should be returned in the result set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// The pagination token for next page of data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
