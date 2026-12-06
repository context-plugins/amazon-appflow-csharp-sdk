using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record ConnectorRuntimeSetting
{
    /// <summary>
    /// Contains value information about the connector runtime setting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("key")]
    public string? Key { get; init; }

    /// <summary>
    /// Data type of the connector runtime setting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataType")]
    public string? DataType { get; init; }

    /// <summary>
    /// Indicates whether this connector runtime setting is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isRequired")]
    public bool? IsRequired { get; init; }

    /// <summary>
    /// A label used for connector runtime setting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("label")]
    public string? Label { get; init; }

    /// <summary>
    /// A description about the connector runtime setting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// Indicates the scope of the connector runtime setting.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scope")]
    public string? Scope { get; init; }

    /// <summary>
    /// Contains default values for the connector runtime setting that are supplied by the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorSuppliedValueOptions")]
    public IReadOnlyList<string>? ConnectorSuppliedValueOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConnectorRuntimeSetting? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Key.ValueEquals(other.Key)
            && DataType.ValueEquals(other.DataType)
            && IsRequired.ValueEquals(other.IsRequired)
            && Label.ValueEquals(other.Label)
            && Description.ValueEquals(other.Description)
            && Scope.ValueEquals(other.Scope)
            && ConnectorSuppliedValueOptions.ValueEquals(other.ConnectorSuppliedValueOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Key);
        hash.AddValue(DataType);
        hash.AddValue(IsRequired);
        hash.AddValue(Label);
        hash.AddValue(Description);
        hash.AddValue(Scope);
        hash.AddValue(ConnectorSuppliedValueOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
