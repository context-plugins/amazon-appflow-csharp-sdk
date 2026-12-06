using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record ConnectorDetail
{
    /// <summary>
    /// A description about the registered connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorDescription")]
    public string? ConnectorDescription { get; init; }

    /// <summary>
    /// The name of the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorName")]
    public string? ConnectorName { get; init; }

    /// <summary>
    /// The owner of the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorOwner")]
    public string? ConnectorOwner { get; init; }

    /// <summary>
    /// The connector version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorVersion")]
    public string? ConnectorVersion { get; init; }

    /// <summary>
    /// The application type of the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("applicationType")]
    public string? ApplicationType { get; init; }

    /// <summary>
    /// The connector type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorType")]
    public ConnectorType? ConnectorType { get; init; }

    /// <summary>
    /// A label used for the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorLabel")]
    public string? ConnectorLabel { get; init; }

    /// <summary>
    /// The time at which the connector was registered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("registeredAt")]
    public DateTimeOffset? RegisteredAt { get; init; }

    /// <summary>
    /// The user who registered the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("registeredBy")]
    public string? RegisteredBy { get; init; }

    /// <summary>
    /// The provisioning type that the connector uses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorProvisioningType")]
    public ConnectorProvisioningTypeConnectorDetail? ConnectorProvisioningType { get; init; }

    /// <summary>
    /// The connection mode that the connector supports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorModes")]
    public IReadOnlyList<string>? ConnectorModes { get; init; }

    /// <summary>
    /// The data transfer types that the connector supports. RECORD Structured records. FILE Files or binary data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supportedDataTransferTypes")]
    public IReadOnlyList<SupportedDataTransferType>? SupportedDataTransferTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConnectorDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ConnectorDescription.ValueEquals(other.ConnectorDescription)
            && ConnectorName.ValueEquals(other.ConnectorName)
            && ConnectorOwner.ValueEquals(other.ConnectorOwner)
            && ConnectorVersion.ValueEquals(other.ConnectorVersion)
            && ApplicationType.ValueEquals(other.ApplicationType)
            && ConnectorType.ValueEquals(other.ConnectorType)
            && ConnectorLabel.ValueEquals(other.ConnectorLabel)
            && RegisteredAt.ValueEquals(other.RegisteredAt)
            && RegisteredBy.ValueEquals(other.RegisteredBy)
            && ConnectorProvisioningType.ValueEquals(other.ConnectorProvisioningType)
            && ConnectorModes.ValueEquals(other.ConnectorModes)
            && SupportedDataTransferTypes.ValueEquals(other.SupportedDataTransferTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ConnectorDescription);
        hash.AddValue(ConnectorName);
        hash.AddValue(ConnectorOwner);
        hash.AddValue(ConnectorVersion);
        hash.AddValue(ApplicationType);
        hash.AddValue(ConnectorType);
        hash.AddValue(ConnectorLabel);
        hash.AddValue(RegisteredAt);
        hash.AddValue(RegisteredBy);
        hash.AddValue(ConnectorProvisioningType);
        hash.AddValue(ConnectorModes);
        hash.AddValue(SupportedDataTransferTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
