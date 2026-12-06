using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// Specifies the private connection provisioning status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Failed = new("FAILED");

    public static readonly Status Pending = new("PENDING");

    public static readonly Status Created = new("CREATED");

    public TResult Match<TResult>(Func<TResult> onFailed,
        Func<TResult> onPending,
        Func<TResult> onCreated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Failed => onFailed(),
            _ when this == Pending => onPending(),
            _ when this == Created => onCreated(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailed, Action onPending, Action onCreated, Action<string> otherwise)
    {
        if (this == Failed) onFailed();
        else if (this == Pending) onPending();
        else if (this == Created) onCreated();
        else otherwise(Value);
    }
}
