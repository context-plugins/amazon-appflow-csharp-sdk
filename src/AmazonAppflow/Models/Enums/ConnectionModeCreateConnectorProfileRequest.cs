using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// Indicates the connection mode and specifies whether it is public or private. Private flows use Amazon Web Services PrivateLink to route data over Amazon Web Services infrastructure without exposing it to the public internet.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectionModeCreateConnectorProfileRequest>))]
public sealed class ConnectionModeCreateConnectorProfileRequest : OpenStringEnum<ConnectionModeCreateConnectorProfileRequest>
{
    private ConnectionModeCreateConnectorProfileRequest(string value) : base(value)
    {
    }

    public static readonly ConnectionModeCreateConnectorProfileRequest Public = new("Public");

    public static readonly ConnectionModeCreateConnectorProfileRequest Private = new("Private");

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
