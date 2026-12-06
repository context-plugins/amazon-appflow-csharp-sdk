using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record CustomAuthCredentials
{
    /// <summary>
    /// The custom authentication type that the connector uses.
    /// </summary>
    [JsonPropertyName("customAuthenticationType")]
    public required string CustomAuthenticationType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A map that holds custom authentication credentials.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("credentialsMap")]
    public IReadOnlyDictionary<string, string>? CredentialsMap
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CustomAuthCredentials? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CustomAuthenticationType.ValueEquals(other.CustomAuthenticationType)
            && CredentialsMap.ValueEquals(other.CredentialsMap)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CustomAuthenticationType);
        hash.AddValue(CredentialsMap);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
