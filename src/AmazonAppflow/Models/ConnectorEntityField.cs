using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record ConnectorEntityField
{
    /// <summary>
    /// The unique identifier of the connector field.
    /// </summary>
    [JsonPropertyName("identifier")]
    public required string Identifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The parent identifier of the connector field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentIdentifier")]
    public string? ParentIdentifier { get; init; }

    /// <summary>
    /// The label applied to a connector entity field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("label")]
    public string? Label { get; init; }

    /// <summary>
    /// Booelan value that indicates whether this field can be used as a primary key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isPrimaryKey")]
    public bool? IsPrimaryKey { get; init; }

    /// <summary>
    /// Default value that can be assigned to this field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultValue")]
    public string? DefaultValue { get; init; }

    /// <summary>
    /// Booelan value that indicates whether this field is deprecated or not.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isDeprecated")]
    public bool? IsDeprecated { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supportedFieldTypeDetails")]
    public SupportedFieldTypeDetails? SupportedFieldTypeDetails { get; init; }

    /// <summary>
    /// A description of the connector entity field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceProperties")]
    public SourceFieldProperties? SourceProperties { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationProperties")]
    public DestinationFieldProperties? DestinationProperties { get; init; }

    /// <summary>
    /// A map that has specific properties related to the ConnectorEntityField.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("customProperties")]
    public IReadOnlyDictionary<string, string>? CustomProperties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConnectorEntityField? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Identifier.ValueEquals(other.Identifier)
            && ParentIdentifier.ValueEquals(other.ParentIdentifier)
            && Label.ValueEquals(other.Label)
            && IsPrimaryKey.ValueEquals(other.IsPrimaryKey)
            && DefaultValue.ValueEquals(other.DefaultValue)
            && IsDeprecated.ValueEquals(other.IsDeprecated)
            && SupportedFieldTypeDetails.ValueEquals(other.SupportedFieldTypeDetails)
            && Description.ValueEquals(other.Description)
            && SourceProperties.ValueEquals(other.SourceProperties)
            && DestinationProperties.ValueEquals(other.DestinationProperties)
            && CustomProperties.ValueEquals(other.CustomProperties)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Identifier);
        hash.AddValue(ParentIdentifier);
        hash.AddValue(Label);
        hash.AddValue(IsPrimaryKey);
        hash.AddValue(DefaultValue);
        hash.AddValue(IsDeprecated);
        hash.AddValue(SupportedFieldTypeDetails);
        hash.AddValue(Description);
        hash.AddValue(SourceProperties);
        hash.AddValue(DestinationProperties);
        hash.AddValue(CustomProperties);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
