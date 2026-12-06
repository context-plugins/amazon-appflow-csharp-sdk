using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// Specifies the particular task implementation that Amazon AppFlow performs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TaskType>))]
public sealed class TaskType : OpenStringEnum<TaskType>
{
    private TaskType(string value) : base(value)
    {
    }

    public static readonly TaskType Arithmetic = new("Arithmetic");

    public static readonly TaskType Filter = new("Filter");

    public static readonly TaskType Map = new("Map");

    public static readonly TaskType MapAll = new("Map_all");

    public static readonly TaskType Mask = new("Mask");

    public static readonly TaskType Merge = new("Merge");

    public static readonly TaskType Passthrough = new("Passthrough");

    public static readonly TaskType Truncate = new("Truncate");

    public static readonly TaskType Validate = new("Validate");

    public static readonly TaskType Partition = new("Partition");

    public TResult Match<TResult>(Func<TResult> onArithmetic,
        Func<TResult> onFilter,
        Func<TResult> onMap,
        Func<TResult> onMapAll,
        Func<TResult> onMask,
        Func<TResult> onMerge,
        Func<TResult> onPassthrough,
        Func<TResult> onTruncate,
        Func<TResult> onValidate,
        Func<TResult> onPartition,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Arithmetic => onArithmetic(),
            _ when this == Filter => onFilter(),
            _ when this == Map => onMap(),
            _ when this == MapAll => onMapAll(),
            _ when this == Mask => onMask(),
            _ when this == Merge => onMerge(),
            _ when this == Passthrough => onPassthrough(),
            _ when this == Truncate => onTruncate(),
            _ when this == Validate => onValidate(),
            _ when this == Partition => onPartition(),
            _ => otherwise(Value)
        };

    public void Match(Action onArithmetic,
        Action onFilter,
        Action onMap,
        Action onMapAll,
        Action onMask,
        Action onMerge,
        Action onPassthrough,
        Action onTruncate,
        Action onValidate,
        Action onPartition,
        Action<string> otherwise)
    {
        if (this == Arithmetic) onArithmetic();
        else if (this == Filter) onFilter();
        else if (this == Map) onMap();
        else if (this == MapAll) onMapAll();
        else if (this == Mask) onMask();
        else if (this == Merge) onMerge();
        else if (this == Passthrough) onPassthrough();
        else if (this == Truncate) onTruncate();
        else if (this == Validate) onValidate();
        else if (this == Partition) onPartition();
        else otherwise(Value);
    }
}
