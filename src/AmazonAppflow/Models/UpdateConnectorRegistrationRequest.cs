using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record UpdateConnectorRegistrationRequest
{
    /// <summary>
    /// The name of the connector. The name is unique for each connector registration in your AWS account.
    /// </summary>
    [JsonPropertyName("connectorLabel")]
    public required string ConnectorLabel
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description about the update that you're applying to the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorProvisioningConfig")]
    public ConnectorProvisioningConfig? ConnectorProvisioningConfig { get; init; }

    /// <summary>
    /// The clientToken parameter is an idempotency token. It ensures that your UpdateConnectorRegistration request completes only once. You choose the value to pass. For example, if you don't receive a response from your request, you can safely retry the request with the same clientToken parameter value. If you omit a clientToken value, the Amazon Web Services SDK that you are using inserts a value for you. This way, the SDK can safely retry requests multiple times after a network error. You must provide your own value for other use cases. If you specify input parameters that differ from your first r
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
