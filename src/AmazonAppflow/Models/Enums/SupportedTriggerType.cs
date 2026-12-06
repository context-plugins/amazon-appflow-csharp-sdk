using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SupportedTriggerType>))]
public sealed class SupportedTriggerType : OpenStringEnum<SupportedTriggerType>
{
    private SupportedTriggerType(string value) : base(value)
    {
    }

    public static readonly SupportedTriggerType Scheduled = new("Scheduled");

    public static readonly SupportedTriggerType Event = new("Event");

    public static readonly SupportedTriggerType OnDemand = new("OnDemand");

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
