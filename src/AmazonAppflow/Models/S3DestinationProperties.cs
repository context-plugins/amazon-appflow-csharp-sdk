using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record S3DestinationProperties
{
    /// <summary>
    /// The Amazon S3 bucket name in which Amazon AppFlow places the transferred data.
    /// </summary>
    [JsonPropertyName("bucketName")]
    public required string BucketName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The object key for the destination bucket in which Amazon AppFlow places the files.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bucketPrefix")]
    public string? BucketPrefix { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("s3OutputFormatConfig")]
    public S3OutputFormatConfig? S3OutputFormatConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
