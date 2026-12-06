using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record OAuth2Defaults
{
    /// <summary>
    /// OAuth 2.0 scopes that the connector supports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oauthScopes")]
    public IReadOnlyList<string>? OauthScopes { get; init; }

    /// <summary>
    /// Token URLs that can be used for OAuth 2.0 authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenUrls")]
    public IReadOnlyList<string>? TokenUrls { get; init; }

    /// <summary>
    /// Auth code URLs that can be used for OAuth 2.0 authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authCodeUrls")]
    public IReadOnlyList<string>? AuthCodeUrls { get; init; }

    /// <summary>
    /// OAuth 2.0 grant types supported by the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oauth2GrantTypesSupported")]
    public IReadOnlyList<Oauth2GrantTypesSupported>? Oauth2GrantTypesSupported { get; init; }

    /// <summary>
    /// List of custom parameters required for OAuth 2.0 authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oauth2CustomProperties")]
    public IReadOnlyList<OAuth2CustomParameter>? Oauth2CustomProperties { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OAuth2Defaults? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OauthScopes.ValueEquals(other.OauthScopes)
            && TokenUrls.ValueEquals(other.TokenUrls)
            && AuthCodeUrls.ValueEquals(other.AuthCodeUrls)
            && Oauth2GrantTypesSupported.ValueEquals(other.Oauth2GrantTypesSupported)
            && Oauth2CustomProperties.ValueEquals(other.Oauth2CustomProperties)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OauthScopes);
        hash.AddValue(TokenUrls);
        hash.AddValue(AuthCodeUrls);
        hash.AddValue(Oauth2GrantTypesSupported);
        hash.AddValue(Oauth2CustomProperties);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
