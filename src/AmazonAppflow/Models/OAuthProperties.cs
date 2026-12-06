using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record OAuthProperties
{
    /// <summary>
    /// The token url required to fetch access/refresh tokens using authorization code and also to refresh expired access token using refresh token.
    /// </summary>
    [JsonPropertyName("tokenUrl")]
    public required string TokenUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The authorization code url required to redirect to SAP Login Page to fetch authorization code for OAuth type authentication.
    /// </summary>
    [JsonPropertyName("authCodeUrl")]
    public required string AuthCodeUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The OAuth scopes required for OAuth type authentication.
    /// </summary>
    [JsonPropertyName("oAuthScopes")]
    public required IReadOnlyList<string> OAuthScopes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OAuthProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TokenUrl.ValueEquals(other.TokenUrl)
            && AuthCodeUrl.ValueEquals(other.AuthCodeUrl)
            && OAuthScopes.ValueEquals(other.OAuthScopes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TokenUrl);
        hash.AddValue(AuthCodeUrl);
        hash.AddValue(OAuthScopes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
