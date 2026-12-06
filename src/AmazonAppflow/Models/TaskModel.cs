using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record TaskModel
{
    /// <summary>
    /// The source fields to which a particular task is applied.
    /// </summary>
    [JsonPropertyName("sourceFields")]
    public required IReadOnlyList<string> SourceFields
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorOperator")]
    public ConnectorOperator? ConnectorOperator { get; init; }

    /// <summary>
    /// A field in a destination connector, or a field value against which Amazon AppFlow validates a source field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationField")]
    public string? DestinationField { get; init; }

    /// <summary>
    /// Specifies the particular task implementation that Amazon AppFlow performs.
    /// </summary>
    [JsonPropertyName("taskType")]
    public required TaskType TaskType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A map used to store task-related information. The execution service looks for particular information based on the TaskType.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taskProperties")]
    public IReadOnlyDictionary<string, string>? TaskProperties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(TaskModel? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SourceFields.ValueEquals(other.SourceFields)
            && ConnectorOperator.ValueEquals(other.ConnectorOperator)
            && DestinationField.ValueEquals(other.DestinationField)
            && TaskType.ValueEquals(other.TaskType)
            && TaskProperties.ValueEquals(other.TaskProperties)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SourceFields);
        hash.AddValue(ConnectorOperator);
        hash.AddValue(DestinationField);
        hash.AddValue(TaskType);
        hash.AddValue(TaskProperties);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
