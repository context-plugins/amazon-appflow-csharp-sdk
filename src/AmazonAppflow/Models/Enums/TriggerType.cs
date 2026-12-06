using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// Specifies the type of flow trigger. This can be OnDemand, Scheduled, or Event.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TriggerType>))]
public sealed class TriggerType : OpenStringEnum<TriggerType>
{
    private TriggerType(string value) : base(value)
    {
    }

    public static readonly TriggerType Scheduled = new("Scheduled");

    public static readonly TriggerType Event = new("Event");

    public static readonly TriggerType OnDemand = new("OnDemand");

    public TResult Match<TResult>(Func<TResult> onScheduled,
        Func<TResult> onEvent,
        Func<TResult> onOnDemand,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Scheduled => onScheduled(),
            _ when this == Event => onEvent(),
            _ when this == OnDemand => onOnDemand(),
            _ => otherwise(Value)
        };

    public void Match(Action onScheduled, Action onEvent, Action onOnDemand, Action<string> otherwise)
    {
        if (this == Scheduled) onScheduled();
        else if (this == Event) onEvent();
        else if (this == OnDemand) onOnDemand();
        else otherwise(Value);
    }
}
