using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record ZendeskConnectorProfileCredentials
{
    /// <summary>
    /// The identifier for the desired client.
    /// </summary>
    [JsonPropertyName("clientId")]
    public required string ClientId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The client secret used by the OAuth client to authenticate to the authorization server.
    /// </summary>
    [JsonPropertyName("clientSecret")]
    public required string ClientSecret
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The credentials used to access protected Zendesk resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessToken")]
    public string? AccessToken { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oAuthRequest")]
    public ConnectorOAuthRequest? OAuthRequest { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
