using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// The operation to be performed on the provided Amplitude source fields.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Amplitude>))]
public sealed class Amplitude : OpenStringEnum<Amplitude>
{
    private Amplitude(string value) : base(value)
    {
    }

    public static readonly Amplitude Between = new("BETWEEN");

    public TResult Match<TResult>(Func<TResult> onBetween, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Between => onBetween(),
            _ => otherwise(Value)
        };

    public void Match(Action onBetween, Action<string> otherwise)
    {
        if (this == Between) onBetween();
        else otherwise(Value);
    }
}
