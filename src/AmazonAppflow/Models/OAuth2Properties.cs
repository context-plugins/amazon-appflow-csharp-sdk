using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record OAuth2Properties
{
    /// <summary>
    /// The token URL required for OAuth 2.0 authentication.
    /// </summary>
    [JsonPropertyName("tokenUrl")]
    public required string TokenUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The OAuth 2.0 grant type used by connector for OAuth 2.0 authentication.
    /// </summary>
    [JsonPropertyName("oAuth2GrantType")]
    public required OAuth2GrantType OAuth2GrantType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Associates your token URL with a map of properties that you define. Use this parameter to provide any additional details that the connector requires to authenticate your request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tokenUrlCustomProperties")]
    public IReadOnlyDictionary<string, string>? TokenUrlCustomProperties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OAuth2Properties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return TokenUrl.ValueEquals(other.TokenUrl)
            && OAuth2GrantType.ValueEquals(other.OAuth2GrantType)
            && TokenUrlCustomProperties.ValueEquals(other.TokenUrlCustomProperties)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(TokenUrl);
        hash.AddValue(OAuth2GrantType);
        hash.AddValue(TokenUrlCustomProperties);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
