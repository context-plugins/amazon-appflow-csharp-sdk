using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// Indicates the connection mode and if it is public or private.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectionMode>))]
public sealed class ConnectionMode : OpenStringEnum<ConnectionMode>
{
    private ConnectionMode(string value) : base(value)
    {
    }

    public static readonly ConnectionMode Public = new("Public");

    public static readonly ConnectionMode Private = new("Private");

    public TResult Match<TResult>(Func<TResult> onPublic, Func<TResult> onPrivate, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Public => onPublic(),
            _ when this == Private => onPrivate(),
            _ => otherwise(Value)
        };

    public void Match(Action onPublic, Action onPrivate, Action<string> otherwise)
    {
        if (this == Public) onPublic();
        else if (this == Private) onPrivate();
        else otherwise(Value);
    }
}
