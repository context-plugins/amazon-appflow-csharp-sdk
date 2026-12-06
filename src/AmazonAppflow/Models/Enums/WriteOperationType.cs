using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// Specifies the type of write operation to be performed in the custom connector when it's used as destination.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WriteOperationType>))]
public sealed class WriteOperationType : OpenStringEnum<WriteOperationType>
{
    private WriteOperationType(string value) : base(value)
    {
    }

    public static readonly WriteOperationType Insert = new("INSERT");

    public static readonly WriteOperationType Upsert = new("UPSERT");

    public static readonly WriteOperationType Update = new("UPDATE");

    public static readonly WriteOperationType Delete = new("DELETE");

    public TResult Match<TResult>(Func<TResult> onInsert,
        Func<TResult> onUpsert,
        Func<TResult> onUpdate,
        Func<TResult> onDelete,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Insert => onInsert(),
            _ when this == Upsert => onUpsert(),
            _ when this == Update => onUpdate(),
            _ when this == Delete => onDelete(),
            _ => otherwise(Value)
        };

    public void Match(Action onInsert, Action onUpsert, Action onUpdate, Action onDelete, Action<string> otherwise)
    {
        if (this == Insert) onInsert();
        else if (this == Upsert) onUpsert();
        else if (this == Update) onUpdate();
        else if (this == Delete) onDelete();
        else otherwise(Value);
    }
}
