using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record FieldTypeDetails
{
    /// <summary>
    /// The type of field, such as string, integer, date, and so on.
    /// </summary>
    [JsonPropertyName("fieldType")]
    public required string FieldType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of operators supported by a field.
    /// </summary>
    [JsonPropertyName("filterOperators")]
    public required IReadOnlyList<FilterOperator> FilterOperators
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of values that a field can contain. For example, a Boolean fieldType can have two values: "true" and "false".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supportedValues")]
    public IReadOnlyList<string>? SupportedValues { get; init; }

    /// <summary>
    /// The regular expression pattern for the field name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("valueRegexPattern")]
    public string? ValueRegexPattern { get; init; }

    /// <summary>
    /// The date format that the field supports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supportedDateFormat")]
    public string? SupportedDateFormat { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldValueRange")]
    public RangeModel? FieldValueRange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fieldLengthRange")]
    public RangeModel? FieldLengthRange { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FieldTypeDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FieldType.ValueEquals(other.FieldType)
            && FilterOperators.ValueEquals(other.FilterOperators)
            && SupportedValues.ValueEquals(other.SupportedValues)
            && ValueRegexPattern.ValueEquals(other.ValueRegexPattern)
            && SupportedDateFormat.ValueEquals(other.SupportedDateFormat)
            && FieldValueRange.ValueEquals(other.FieldValueRange)
            && FieldLengthRange.ValueEquals(other.FieldLengthRange)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FieldType);
        hash.AddValue(FilterOperators);
        hash.AddValue(SupportedValues);
        hash.AddValue(ValueRegexPattern);
        hash.AddValue(SupportedDateFormat);
        hash.AddValue(FieldValueRange);
        hash.AddValue(FieldLengthRange);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
