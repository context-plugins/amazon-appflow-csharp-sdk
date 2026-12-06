using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record PardotConnectorProfileProperties
{
    /// <summary>
    /// The location of the Salesforce Pardot resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceUrl")]
    public string? InstanceUrl { get; init; }

    /// <summary>
    /// Indicates whether the connector profile applies to a sandbox or production environment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isSandboxEnvironment")]
    public bool? IsSandboxEnvironment { get; init; }

    /// <summary>
    /// The business unit id of Salesforce Pardot instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("businessUnitId")]
    public string? BusinessUnitId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
