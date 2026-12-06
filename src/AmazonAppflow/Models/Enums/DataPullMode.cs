using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// Specifies whether a scheduled flow has an incremental data transfer or a complete data transfer for each flow run.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DataPullMode>))]
public sealed class DataPullMode : OpenStringEnum<DataPullMode>
{
    private DataPullMode(string value) : base(value)
    {
    }

    public static readonly DataPullMode Incremental = new("Incremental");

    public static readonly DataPullMode Complete = new("Complete");

    public TResult Match<TResult>(Func<TResult> onIncremental,
        Func<TResult> onComplete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Incremental => onIncremental(),
            _ when this == Complete => onComplete(),
            _ => otherwise(Value)
        };

    public void Match(Action onIncremental, Action onComplete, Action<string> otherwise)
    {
        if (this == Incremental) onIncremental();
        else if (this == Complete) onComplete();
        else otherwise(Value);
    }
}
