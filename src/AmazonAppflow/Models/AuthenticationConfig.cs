using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record AuthenticationConfig
{
    /// <summary>
    /// Indicates whether basic authentication is supported by the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isBasicAuthSupported")]
    public bool? IsBasicAuthSupported { get; init; }

    /// <summary>
    /// Indicates whether API key authentication is supported by the connector
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isApiKeyAuthSupported")]
    public bool? IsApiKeyAuthSupported { get; init; }

    /// <summary>
    /// Indicates whether OAuth 2.0 authentication is supported by the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isOAuth2Supported")]
    public bool? IsOAuth2Supported { get; init; }

    /// <summary>
    /// Indicates whether custom authentication is supported by the connector
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isCustomAuthSupported")]
    public bool? IsCustomAuthSupported { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oAuth2Defaults")]
    public OAuth2Defaults? OAuth2Defaults { get; init; }

    /// <summary>
    /// Contains information required for custom authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customAuthConfigs")]
    public IReadOnlyList<CustomAuthConfig>? CustomAuthConfigs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AuthenticationConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IsBasicAuthSupported.ValueEquals(other.IsBasicAuthSupported)
            && IsApiKeyAuthSupported.ValueEquals(other.IsApiKeyAuthSupported)
            && IsOAuth2Supported.ValueEquals(other.IsOAuth2Supported)
            && IsCustomAuthSupported.ValueEquals(other.IsCustomAuthSupported)
            && OAuth2Defaults.ValueEquals(other.OAuth2Defaults)
            && CustomAuthConfigs.ValueEquals(other.CustomAuthConfigs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IsBasicAuthSupported);
        hash.AddValue(IsApiKeyAuthSupported);
        hash.AddValue(IsOAuth2Supported);
        hash.AddValue(IsCustomAuthSupported);
        hash.AddValue(OAuth2Defaults);
        hash.AddValue(CustomAuthConfigs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
