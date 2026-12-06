using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record CustomAuthConfig
{
    /// <summary>
    /// The authentication type that the custom connector uses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customAuthenticationType")]
    public string? CustomAuthenticationType { get; init; }

    /// <summary>
    /// Information about authentication parameters required for authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authParameters")]
    public IReadOnlyList<AuthParameter>? AuthParameters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CustomAuthConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CustomAuthenticationType.ValueEquals(other.CustomAuthenticationType)
            && AuthParameters.ValueEquals(other.AuthParameters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CustomAuthenticationType);
        hash.AddValue(AuthParameters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
