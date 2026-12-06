using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record SourceFieldProperties
{
    /// <summary>
    /// Indicates whether the field can be returned in a search result.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isRetrievable")]
    public bool? IsRetrievable { get; init; }

    /// <summary>
    /// Indicates if the field can be queried.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isQueryable")]
    public bool? IsQueryable { get; init; }

    /// <summary>
    /// Indicates if this timestamp field can be used for incremental queries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isTimestampFieldForIncrementalQueries")]
    public bool? IsTimestampFieldForIncrementalQueries { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
