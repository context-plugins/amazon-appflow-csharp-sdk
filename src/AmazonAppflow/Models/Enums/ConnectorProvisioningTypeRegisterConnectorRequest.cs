using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// The provisioning type of the connector. Currently the only supported value is LAMBDA.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectorProvisioningTypeRegisterConnectorRequest>))]
public sealed class ConnectorProvisioningTypeRegisterConnectorRequest : OpenStringEnum<ConnectorProvisioningTypeRegisterConnectorRequest>
{
    private ConnectorProvisioningTypeRegisterConnectorRequest(string value) : base(value)
    {
    }

    public static readonly ConnectorProvisioningTypeRegisterConnectorRequest Lambda = new("LAMBDA");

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
