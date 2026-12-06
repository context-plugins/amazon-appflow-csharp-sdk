using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record SnowflakeConnectorProfileProperties
{
    /// <summary>
    /// The name of the Snowflake warehouse.
    /// </summary>
    [JsonPropertyName("warehouse")]
    public required string Warehouse
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the Amazon S3 stage that was created while setting up an Amazon S3 stage in the Snowflake account. This is written in the following format: .
    /// </summary>
    [JsonPropertyName("stage")]
    public required string Stage
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the Amazon S3 bucket associated with Snowflake.
    /// </summary>
    [JsonPropertyName("bucketName")]
    public required string BucketName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The bucket path that refers to the Amazon S3 bucket associated with Snowflake.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bucketPrefix")]
    public string? BucketPrefix { get; init; }

    /// <summary>
    /// The Snowflake Private Link service name to be used for private data transfers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("privateLinkServiceName")]
    public string? PrivateLinkServiceName { get; init; }

    /// <summary>
    /// The name of the account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountName")]
    public string? AccountName { get; init; }

    /// <summary>
    /// The Amazon Web Services Region of the Snowflake account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("region")]
    public string? Region { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
