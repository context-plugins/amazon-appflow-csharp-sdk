using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record SnowflakeDestinationProperties
{
    /// <summary>
    /// The object specified in the Snowflake flow destination.
    /// </summary>
    [JsonPropertyName("object")]
    public required string Object
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The intermediate bucket that Amazon AppFlow uses when moving data into Snowflake.
    /// </summary>
    [JsonPropertyName("intermediateBucketName")]
    public required string IntermediateBucketName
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
    [JsonPropertyName("errorHandlingConfig")]
    public ErrorHandlingConfig? ErrorHandlingConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
