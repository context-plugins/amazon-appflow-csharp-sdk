using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record DestinationFieldProperties
{
    /// <summary>
    /// Specifies if the destination field can be created by the current user.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isCreatable")]
    public bool? IsCreatable { get; init; }

    /// <summary>
    /// Specifies if the destination field can have a null value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isNullable")]
    public bool? IsNullable { get; init; }

    /// <summary>
    /// Specifies if the flow run can either insert new rows in the destination field if they do not already exist, or update them if they do.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isUpsertable")]
    public bool? IsUpsertable { get; init; }

    /// <summary>
    /// Specifies whether the field can be updated during an UPDATE or UPSERT write operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isUpdatable")]
    public bool? IsUpdatable { get; init; }

    /// <summary>
    /// Specifies whether the field can use the default value during a Create operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isDefaultedOnCreate")]
    public bool? IsDefaultedOnCreate { get; init; }

    /// <summary>
    /// A list of supported write operations. For each write operation listed, this field can be used in idFieldNames when that write operation is present as a destination option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supportedWriteOperations")]
    public IReadOnlyList<SupportedWriteOperation>? SupportedWriteOperations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DestinationFieldProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return IsCreatable.ValueEquals(other.IsCreatable)
            && IsNullable.ValueEquals(other.IsNullable)
            && IsUpsertable.ValueEquals(other.IsUpsertable)
            && IsUpdatable.ValueEquals(other.IsUpdatable)
            && IsDefaultedOnCreate.ValueEquals(other.IsDefaultedOnCreate)
            && SupportedWriteOperations.ValueEquals(other.SupportedWriteOperations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(IsCreatable);
        hash.AddValue(IsNullable);
        hash.AddValue(IsUpsertable);
        hash.AddValue(IsUpdatable);
        hash.AddValue(IsDefaultedOnCreate);
        hash.AddValue(SupportedWriteOperations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
