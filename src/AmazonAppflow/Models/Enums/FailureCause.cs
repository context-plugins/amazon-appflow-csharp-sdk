using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// Specifies the private connection provisioning failure cause.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FailureCause>))]
public sealed class FailureCause : OpenStringEnum<FailureCause>
{
    private FailureCause(string value) : base(value)
    {
    }

    public static readonly FailureCause ConnectorAuthentication = new("CONNECTOR_AUTHENTICATION");

    public static readonly FailureCause ConnectorServer = new("CONNECTOR_SERVER");

    public static readonly FailureCause InternalServer = new("INTERNAL_SERVER");

    public static readonly FailureCause AccessDenied = new("ACCESS_DENIED");

    public static readonly FailureCause Validation = new("VALIDATION");

    public TResult Match<TResult>(Func<TResult> onConnectorAuthentication,
        Func<TResult> onConnectorServer,
        Func<TResult> onInternalServer,
        Func<TResult> onAccessDenied,
        Func<TResult> onValidation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ConnectorAuthentication => onConnectorAuthentication(),
            _ when this == ConnectorServer => onConnectorServer(),
            _ when this == InternalServer => onInternalServer(),
            _ when this == AccessDenied => onAccessDenied(),
            _ when this == Validation => onValidation(),
            _ => otherwise(Value)
        };

    public void Match(Action onConnectorAuthentication,
        Action onConnectorServer,
        Action onInternalServer,
        Action onAccessDenied,
        Action onValidation,
        Action<string> otherwise)
    {
        if (this == ConnectorAuthentication) onConnectorAuthentication();
        else if (this == ConnectorServer) onConnectorServer();
        else if (this == InternalServer) onInternalServer();
        else if (this == AccessDenied) onAccessDenied();
        else if (this == Validation) onValidation();
        else otherwise(Value);
    }
}
