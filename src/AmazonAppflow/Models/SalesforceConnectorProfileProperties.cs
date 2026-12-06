using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record SalesforceConnectorProfileProperties
{
    /// <summary>
    /// The location of the Salesforce resource.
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
    /// If the connection mode for the connector profile is private, this parameter sets whether Amazon AppFlow uses the private network to send metadata and authorization calls to Salesforce. Amazon AppFlow sends private calls through Amazon Web Services PrivateLink. These calls travel through Amazon Web Services infrastructure without being exposed to the public internet. Set either of the following values: true Amazon AppFlow sends all calls to Salesforce over the private network. These private calls are: Calls to get metadata about your Salesforce records. This metadata describes your Salesforce o
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("usePrivateLinkForMetadataAndAuthorization")]
    public bool? UsePrivateLinkForMetadataAndAuthorization { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
