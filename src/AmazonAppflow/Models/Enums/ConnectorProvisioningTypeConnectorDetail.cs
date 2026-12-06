using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// The provisioning type that the connector uses.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectorProvisioningTypeConnectorDetail>))]
public sealed class ConnectorProvisioningTypeConnectorDetail : OpenStringEnum<ConnectorProvisioningTypeConnectorDetail>
{
    private ConnectorProvisioningTypeConnectorDetail(string value) : base(value)
    {
    }

    public static readonly ConnectorProvisioningTypeConnectorDetail Lambda = new("LAMBDA");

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
