using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// This specifies the type of write operation to be performed in Salesforce. When the value is UPSERT, then idFieldNames is required.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<WriteOperationTypeSalesforceDestinationProperties>))]
public sealed class WriteOperationTypeSalesforceDestinationProperties : OpenStringEnum<WriteOperationTypeSalesforceDestinationProperties>
{
    private WriteOperationTypeSalesforceDestinationProperties(string value) : base(value)
    {
    }

    public static readonly WriteOperationTypeSalesforceDestinationProperties Insert = new("INSERT");

    public static readonly WriteOperationTypeSalesforceDestinationProperties Upsert = new("UPSERT");

    public static readonly WriteOperationTypeSalesforceDestinationProperties Update = new("UPDATE");

    public static readonly WriteOperationTypeSalesforceDestinationProperties Delete = new("DELETE");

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
