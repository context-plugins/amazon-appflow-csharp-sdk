using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record OAuth2CustomParameter
{
    /// <summary>
    /// The key of the custom parameter required for OAuth 2.0 authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("key")]
    public string? Key { get; init; }

    /// <summary>
    /// Indicates whether the custom parameter for OAuth 2.0 authentication is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isRequired")]
    public bool? IsRequired { get; init; }

    /// <summary>
    /// The label of the custom parameter used for OAuth 2.0 authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("label")]
    public string? Label { get; init; }

    /// <summary>
    /// A description about the custom parameter used for OAuth 2.0 authentication.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Indicates whether this authentication custom parameter is a sensitive field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isSensitiveField")]
    public bool? IsSensitiveField { get; init; }

    /// <summary>
    /// Contains default values for this authentication parameter that are supplied by the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorSuppliedValues")]
    public IReadOnlyList<string>? ConnectorSuppliedValues { get; init; }

    /// <summary>
    /// Indicates whether custom parameter is used with TokenUrl or AuthUrl.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeEnum? Type { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OAuth2CustomParameter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Key.ValueEquals(other.Key)
            && IsRequired.ValueEquals(other.IsRequired)
            && Label.ValueEquals(other.Label)
            && Description.ValueEquals(other.Description)
            && IsSensitiveField.ValueEquals(other.IsSensitiveField)
            && ConnectorSuppliedValues.ValueEquals(other.ConnectorSuppliedValues)
            && Type.ValueEquals(other.Type)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Key);
        hash.AddValue(IsRequired);
        hash.AddValue(Label);
        hash.AddValue(Description);
        hash.AddValue(IsSensitiveField);
        hash.AddValue(ConnectorSuppliedValues);
        hash.AddValue(Type);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
