using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// Indicates the current status of the flow.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FlowStatus>))]
public sealed class FlowStatus : OpenStringEnum<FlowStatus>
{
    private FlowStatus(string value) : base(value)
    {
    }

    public static readonly FlowStatus Active = new("Active");

    public static readonly FlowStatus Deprecated = new("Deprecated");

    public static readonly FlowStatus Deleted = new("Deleted");

    public static readonly FlowStatus Draft = new("Draft");

    public static readonly FlowStatus Errored = new("Errored");

    public static readonly FlowStatus Suspended = new("Suspended");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onDeprecated,
        Func<TResult> onDeleted,
        Func<TResult> onDraft,
        Func<TResult> onErrored,
        Func<TResult> onSuspended,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Deprecated => onDeprecated(),
            _ when this == Deleted => onDeleted(),
            _ when this == Draft => onDraft(),
            _ when this == Errored => onErrored(),
            _ when this == Suspended => onSuspended(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onDeprecated,
        Action onDeleted,
        Action onDraft,
        Action onErrored,
        Action onSuspended,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Deprecated) onDeprecated();
        else if (this == Deleted) onDeleted();
        else if (this == Draft) onDraft();
        else if (this == Errored) onErrored();
        else if (this == Suspended) onSuspended();
        else otherwise(Value);
    }
}
