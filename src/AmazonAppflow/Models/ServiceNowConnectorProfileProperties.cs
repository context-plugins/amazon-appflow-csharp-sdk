using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record ServiceNowConnectorProfileProperties
{
    /// <summary>
    /// The location of the ServiceNow resource.
    /// </summary>
    [JsonPropertyName("instanceUrl")]
    public required string InstanceUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
