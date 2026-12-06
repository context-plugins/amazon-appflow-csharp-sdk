using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record UpsolverS3OutputFormatConfig
{
    /// <summary>
    /// Indicates the file type that Amazon AppFlow places in the Upsolver Amazon S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fileType")]
    public FileTypeUpsolverS3OutputFormatConfig? FileType { get; init; }

    [JsonPropertyName("prefixConfig")]
    public required PrefixConfig PrefixConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aggregationConfig")]
    public AggregationConfig? AggregationConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
