using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// Determines the level of granularity for the date and time that's included in the prefix.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PrefixFormat>))]
public sealed class PrefixFormat : OpenStringEnum<PrefixFormat>
{
    private PrefixFormat(string value) : base(value)
    {
    }

    public static readonly PrefixFormat Year = new("YEAR");

    public static readonly PrefixFormat Month = new("MONTH");

    public static readonly PrefixFormat Day = new("DAY");

    public static readonly PrefixFormat Hour = new("HOUR");

    public static readonly PrefixFormat Minute = new("MINUTE");

    public TResult Match<TResult>(Func<TResult> onYear,
        Func<TResult> onMonth,
        Func<TResult> onDay,
        Func<TResult> onHour,
        Func<TResult> onMinute,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Year => onYear(),
            _ when this == Month => onMonth(),
            _ when this == Day => onDay(),
            _ when this == Hour => onHour(),
            _ when this == Minute => onMinute(),
            _ => otherwise(Value)
        };

    public void Match(Action onYear,
        Action onMonth,
        Action onDay,
        Action onHour,
        Action onMinute,
        Action<string> otherwise)
    {
        if (this == Year) onYear();
        else if (this == Month) onMonth();
        else if (this == Day) onDay();
        else if (this == Hour) onHour();
        else if (this == Minute) onMinute();
        else otherwise(Value);
    }
}
