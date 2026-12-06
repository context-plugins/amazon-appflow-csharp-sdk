using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// You can specify one of the following types: AUTOMATIC The default. Optimizes a flow for datasets that fluctuate in size from small to large. For each flow run, Amazon AppFlow chooses to use the SYNC or ASYNC API type based on the amount of data that the run transfers. SYNC A synchronous API. This type of API optimizes a flow for small to medium-sized datasets. ASYNC An asynchronous API. This type of API optimizes a flow for large datasets.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeDataTransferApi>))]
public sealed class TypeDataTransferApi : OpenStringEnum<TypeDataTransferApi>
{
    private TypeDataTransferApi(string value) : base(value)
    {
    }

    public static readonly TypeDataTransferApi Sync = new("SYNC");

    public static readonly TypeDataTransferApi Async = new("ASYNC");

    public static readonly TypeDataTransferApi Automatic = new("AUTOMATIC");

    public TResult Match<TResult>(Func<TResult> onSync,
        Func<TResult> onAsync,
        Func<TResult> onAutomatic,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sync => onSync(),
            _ when this == Async => onAsync(),
            _ when this == Automatic => onAutomatic(),
            _ => otherwise(Value)
        };

    public void Match(Action onSync, Action onAsync, Action onAutomatic, Action<string> otherwise)
    {
        if (this == Sync) onSync();
        else if (this == Async) onAsync();
        else if (this == Automatic) onAutomatic();
        else otherwise(Value);
    }
}
