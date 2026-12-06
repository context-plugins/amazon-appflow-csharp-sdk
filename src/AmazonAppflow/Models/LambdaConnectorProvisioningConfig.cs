using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record LambdaConnectorProvisioningConfig
{
    /// <summary>
    /// Lambda ARN of the connector being registered.
    /// </summary>
    [JsonPropertyName("lambdaArn")]
    public required string LambdaArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
