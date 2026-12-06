using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record DestinationFlowConfig
{
    /// <summary>
    /// The type of connector, such as Salesforce, Amplitude, and so on.
    /// </summary>
    [JsonPropertyName("connectorType")]
    public required ConnectorTypeVariantCpezpl ConnectorType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The API version that the destination connector uses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiVersion")]
    public string? ApiVersion { get; init; }

    /// <summary>
    /// The name of the connector profile. This name must be unique for each connector profile in the Amazon Web Services account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorProfileName")]
    public string? ConnectorProfileName { get; init; }

    [JsonPropertyName("destinationConnectorProperties")]
    public required DestinationConnectorProperties DestinationConnectorProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
