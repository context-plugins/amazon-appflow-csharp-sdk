using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<WriteOperationTypeVariantDwroqw>))]
public sealed class WriteOperationTypeVariantDwroqw : OpenStringEnum<WriteOperationTypeVariantDwroqw>
{
    private WriteOperationTypeVariantDwroqw(string value) : base(value)
    {
    }

    public static readonly WriteOperationTypeVariantDwroqw Insert = new("INSERT");

    public static readonly WriteOperationTypeVariantDwroqw Upsert = new("UPSERT");

    public static readonly WriteOperationTypeVariantDwroqw Update = new("UPDATE");

    public static readonly WriteOperationTypeVariantDwroqw Delete = new("DELETE");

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
