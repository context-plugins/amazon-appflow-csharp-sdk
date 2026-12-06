using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record SourceFlowConfig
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
    /// The API version of the connector when it's used as a source in the flow.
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

    [JsonPropertyName("sourceConnectorProperties")]
    public required SourceConnectorProperties SourceConnectorProperties
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("incrementalPullConfig")]
    public IncrementalPullConfig? IncrementalPullConfig { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
