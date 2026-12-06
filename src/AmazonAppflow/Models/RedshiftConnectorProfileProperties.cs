using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record RedshiftConnectorProfileProperties
{
    /// <summary>
    /// The JDBC URL of the Amazon Redshift cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("databaseUrl")]
    public string? DatabaseUrl { get; init; }

    /// <summary>
    /// A name for the associated Amazon S3 bucket.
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

    /// <summary>
    /// The Amazon Resource Name (ARN) of IAM role that grants Amazon Redshift read-only access to Amazon S3. For more information, and for the polices that you attach to this role, see Allow Amazon Redshift to access your Amazon AppFlow data in Amazon S3.
    /// </summary>
    [JsonPropertyName("roleArn")]
    public required string RoleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Resource Name (ARN) of an IAM role that permits Amazon AppFlow to access your Amazon Redshift database through the Data API. For more information, and for the polices that you attach to this role, see Allow Amazon AppFlow to access Amazon Redshift databases with the Data API.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataApiRoleArn")]
    public string? DataApiRoleArn { get; init; }

    /// <summary>
    /// Indicates whether the connector profile defines a connection to an Amazon Redshift Serverless data warehouse.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isRedshiftServerless")]
    public bool? IsRedshiftServerless { get; init; }

    /// <summary>
    /// The unique ID that's assigned to an Amazon Redshift cluster.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterIdentifier")]
    public string? ClusterIdentifier { get; init; }

    /// <summary>
    /// The name of an Amazon Redshift workgroup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workgroupName")]
    public string? WorkgroupName { get; init; }

    /// <summary>
    /// The name of an Amazon Redshift database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("databaseName")]
    public string? DatabaseName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
