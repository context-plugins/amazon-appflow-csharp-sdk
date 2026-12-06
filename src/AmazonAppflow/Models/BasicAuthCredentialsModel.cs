using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record BasicAuthCredentialsModel
{
    /// <summary>
    /// The username to use to connect to a resource.
    /// </summary>
    [JsonPropertyName("username")]
    public required string Username
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The password to use to connect to a resource.
    /// </summary>
    [JsonPropertyName("password")]
    public required string Password
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
