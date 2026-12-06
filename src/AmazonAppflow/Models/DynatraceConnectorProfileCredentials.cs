using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record DynatraceConnectorProfileCredentials
{
    /// <summary>
    /// The API tokens used by Dynatrace API to authenticate various API calls.
    /// </summary>
    [JsonPropertyName("apiToken")]
    public required string ApiToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
