using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// The provisioning type used to register the connector.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectorProvisioningType>))]
public sealed class ConnectorProvisioningType : OpenStringEnum<ConnectorProvisioningType>
{
    private ConnectorProvisioningType(string value) : base(value)
    {
    }

    public static readonly ConnectorProvisioningType Lambda = new("LAMBDA");

    public TResult Match<TResult>(Func<TResult> onLambda, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Lambda => onLambda(),
            _ => otherwise(Value)
        };

    public void Match(Action onLambda, Action<string> otherwise)
    {
        if (this == Lambda) onLambda();
        else otherwise(Value);
    }
}
