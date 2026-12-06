using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record IncrementalPullConfig
{
    /// <summary>
    /// A field that specifies the date time or timestamp field as the criteria to use when importing incremental records from the source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("datetimeTypeFieldName")]
    public string? DatetimeTypeFieldName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
