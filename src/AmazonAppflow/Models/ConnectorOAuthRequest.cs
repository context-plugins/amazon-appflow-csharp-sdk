using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record ConnectorOAuthRequest
{
    /// <summary>
    /// The code provided by the connector when it has been authenticated via the connected app.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authCode")]
    public string? AuthCode { get; init; }

    /// <summary>
    /// The URL to which the authentication server redirects the browser after authorization has been granted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("redirectUri")]
    public string? RedirectUri { get; init; }

    /// <summary>
    /// The code verifier used in the PKCE (Proof Key for Code Exchange) OAuth flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("codeVerifier")]
    public string? CodeVerifier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
