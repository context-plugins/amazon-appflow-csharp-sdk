using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SupportedSchedulingFrequency>))]
public sealed class SupportedSchedulingFrequency : OpenStringEnum<SupportedSchedulingFrequency>
{
    private SupportedSchedulingFrequency(string value) : base(value)
    {
    }

    public static readonly SupportedSchedulingFrequency Byminute = new("BYMINUTE");

    public static readonly SupportedSchedulingFrequency Hourly = new("HOURLY");

    public static readonly SupportedSchedulingFrequency Daily = new("DAILY");

    public static readonly SupportedSchedulingFrequency Weekly = new("WEEKLY");

    public static readonly SupportedSchedulingFrequency Monthly = new("MONTHLY");

    public static readonly SupportedSchedulingFrequency Once = new("ONCE");

    public TResult Match<TResult>(Func<TResult> onByminute,
        Func<TResult> onHourly,
        Func<TResult> onDaily,
        Func<TResult> onWeekly,
        Func<TResult> onMonthly,
        Func<TResult> onOnce,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Byminute => onByminute(),
            _ when this == Hourly => onHourly(),
            _ when this == Daily => onDaily(),
            _ when this == Weekly => onWeekly(),
            _ when this == Monthly => onMonthly(),
            _ when this == Once => onOnce(),
            _ => otherwise(Value)
        };

    public void Match(Action onByminute,
        Action onHourly,
        Action onDaily,
        Action onWeekly,
        Action onMonthly,
        Action onOnce,
        Action<string> otherwise)
    {
        if (this == Byminute) onByminute();
        else if (this == Hourly) onHourly();
        else if (this == Daily) onDaily();
        else if (this == Weekly) onWeekly();
        else if (this == Monthly) onMonthly();
        else if (this == Once) onOnce();
        else otherwise(Value);
    }
}
