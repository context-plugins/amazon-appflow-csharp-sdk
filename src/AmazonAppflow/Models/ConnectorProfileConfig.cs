using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record ConnectorProfileConfig
{
    [JsonPropertyName("connectorProfileProperties")]
    public required ConnectorProfileProperties ConnectorProfileProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorProfileCredentials")]
    public ConnectorProfileCredentials? ConnectorProfileCredentials { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
