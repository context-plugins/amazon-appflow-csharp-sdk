using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record DatadogConnectorProfileCredentials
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
    /// Application keys, in conjunction with your API key, give you full access to Datadog’s programmatic API. Application keys are associated with the user account that created them. The application key is used to log all requests made to the API.
    /// </summary>
    [JsonPropertyName("applicationKey")]
    public required string ApplicationKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
