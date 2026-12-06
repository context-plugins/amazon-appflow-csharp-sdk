using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record ErrorHandlingConfig
{
    /// <summary>
    /// Specifies if the flow should fail after the first instance of a failure when attempting to place data in the destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failOnFirstDestinationError")]
    public bool? FailOnFirstDestinationError { get; init; }

    /// <summary>
    /// Specifies the Amazon S3 bucket prefix.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bucketPrefix")]
    public string? BucketPrefix { get; init; }

    /// <summary>
    /// Specifies the name of the Amazon S3 bucket.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bucketName")]
    public string? BucketName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
