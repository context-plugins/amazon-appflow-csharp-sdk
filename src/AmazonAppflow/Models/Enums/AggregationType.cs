using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// Specifies whether Amazon AppFlow aggregates the flow records into a single file, or leave them unaggregated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AggregationType>))]
public sealed class AggregationType : OpenStringEnum<AggregationType>
{
    private AggregationType(string value) : base(value)
    {
    }

    public static readonly AggregationType None = new("None");

    public static readonly AggregationType SingleFile = new("SingleFile");

    public TResult Match<TResult>(Func<TResult> onNone, Func<TResult> onSingleFile, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == SingleFile => onSingleFile(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onSingleFile, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == SingleFile) onSingleFile();
        else otherwise(Value);
    }
}
