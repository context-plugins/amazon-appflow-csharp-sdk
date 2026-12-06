using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record DeleteConnectorProfileRequest
{
    /// <summary>
    /// The name of the connector profile. The name is unique for each ConnectorProfile in your account.
    /// </summary>
    [JsonPropertyName("connectorProfileName")]
    public required string ConnectorProfileName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Indicates whether Amazon AppFlow should delete the profile, even if it is currently in use in one or more flows.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("forceDelete")]
    public bool? ForceDelete { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
