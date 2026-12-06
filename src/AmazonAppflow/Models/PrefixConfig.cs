using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record PrefixConfig
{
    /// <summary>
    /// Determines the format of the prefix, and whether it applies to the file name, file path, or both.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("prefixType")]
    public PrefixType? PrefixType { get; init; }

    /// <summary>
    /// Determines the level of granularity for the date and time that's included in the prefix.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("prefixFormat")]
    public PrefixFormat? PrefixFormat { get; init; }

    /// <summary>
    /// Specifies whether the destination file path includes either or both of the following elements: EXECUTION_ID The ID that Amazon AppFlow assigns to the flow run. SCHEMA_VERSION The version number of your data schema. Amazon AppFlow assigns this version number. The version number increases by one when you change any of the following settings in your flow configuration: Source-to-destination field mappings Field data types Partition keys
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pathPrefixHierarchy")]
    public IReadOnlyList<PathPrefixHierarchy>? PathPrefixHierarchy { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PrefixConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PrefixType.ValueEquals(other.PrefixType)
            && PrefixFormat.ValueEquals(other.PrefixFormat)
            && PathPrefixHierarchy.ValueEquals(other.PathPrefixHierarchy)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PrefixType);
        hash.AddValue(PrefixFormat);
        hash.AddValue(PathPrefixHierarchy);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
