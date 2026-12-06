using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record TrendmicroConnectorProfileCredentials
{
    /// <summary>
    /// The Secret Access Key portion of the credentials.
    /// </summary>
    [JsonPropertyName("apiSecretKey")]
    public required string ApiSecretKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
