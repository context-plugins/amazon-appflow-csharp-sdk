using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record CustomConnectorProfileProperties
{
    /// <summary>
    /// A map of properties that are required to create a profile for the custom connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("profileProperties")]
    public IReadOnlyDictionary<string, string>? ProfileProperties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oAuth2Properties")]
    public OAuth2Properties? OAuth2Properties { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CustomConnectorProfileProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ProfileProperties.ValueEquals(other.ProfileProperties)
            && OAuth2Properties.ValueEquals(other.OAuth2Properties)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ProfileProperties);
        hash.AddValue(OAuth2Properties);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
