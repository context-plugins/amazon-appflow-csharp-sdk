using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// The operation to be performed on the provided Google Analytics source fields.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GoogleAnalytics>))]
public sealed class GoogleAnalytics : OpenStringEnum<GoogleAnalytics>
{
    private GoogleAnalytics(string value) : base(value)
    {
    }

    public static readonly GoogleAnalytics Projection = new("PROJECTION");

    public static readonly GoogleAnalytics Between = new("BETWEEN");

    public TResult Match<TResult>(Func<TResult> onProjection,
        Func<TResult> onBetween,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Projection => onProjection(),
            _ when this == Between => onBetween(),
            _ => otherwise(Value)
        };

    public void Match(Action onProjection, Action onBetween, Action<string> otherwise)
    {
        if (this == Projection) onProjection();
        else if (this == Between) onBetween();
        else otherwise(Value);
    }
}
