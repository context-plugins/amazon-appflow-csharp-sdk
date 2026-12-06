using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record TriggerConfig
{
    /// <summary>
    /// Specifies the type of flow trigger. This can be OnDemand, Scheduled, or Event.
    /// </summary>
    [JsonPropertyName("triggerType")]
    public required TriggerType TriggerType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("triggerProperties")]
    public TriggerProperties? TriggerProperties { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
