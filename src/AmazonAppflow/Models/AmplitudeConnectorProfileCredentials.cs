using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record AmplitudeConnectorProfileCredentials
{
    /// <summary>
    /// A unique alphanumeric identifier used to authenticate a user, developer, or calling program to your API.
    /// </summary>
    [JsonPropertyName("apiKey")]
    public required string ApiKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Secret Access Key portion of the credentials.
    /// </summary>
    [JsonPropertyName("secretKey")]
    public required string SecretKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
