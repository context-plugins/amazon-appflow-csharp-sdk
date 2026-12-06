using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record ConnectorConfiguration
{
    /// <summary>
    /// Specifies whether the connector can be used as a source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canUseAsSource")]
    public bool? CanUseAsSource { get; init; }

    /// <summary>
    /// Specifies whether the connector can be used as a destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("canUseAsDestination")]
    public bool? CanUseAsDestination { get; init; }

    /// <summary>
    /// Lists the connectors that are available for use as destinations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supportedDestinationConnectors")]
    public IReadOnlyList<SupportedDestinationConnector>? SupportedDestinationConnectors { get; init; }

    /// <summary>
    /// Specifies the supported flow frequency for that connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supportedSchedulingFrequencies")]
    public IReadOnlyList<SupportedSchedulingFrequency>? SupportedSchedulingFrequencies { get; init; }

    /// <summary>
    /// Specifies if PrivateLink is enabled for that connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isPrivateLinkEnabled")]
    public bool? IsPrivateLinkEnabled { get; init; }

    /// <summary>
    /// Specifies if a PrivateLink endpoint URL is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("isPrivateLinkEndpointUrlRequired")]
    public bool? IsPrivateLinkEndpointUrlRequired { get; init; }

    /// <summary>
    /// Specifies the supported trigger types for the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supportedTriggerTypes")]
    public IReadOnlyList<SupportedTriggerType>? SupportedTriggerTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorMetadata")]
    public ConnectorMetadata? ConnectorMetadata { get; init; }

    /// <summary>
    /// The connector type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorType")]
    public ConnectorType? ConnectorType { get; init; }

    /// <summary>
    /// The label used for registering the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorLabel")]
    public string? ConnectorLabel { get; init; }

    /// <summary>
    /// A description about the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorDescription")]
    public string? ConnectorDescription { get; init; }

    /// <summary>
    /// The owner who developed the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorOwner")]
    public string? ConnectorOwner { get; init; }

    /// <summary>
    /// The connector name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorName")]
    public string? ConnectorName { get; init; }

    /// <summary>
    /// The connector version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorVersion")]
    public string? ConnectorVersion { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) for the registered connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorArn")]
    public string? ConnectorArn { get; init; }

    /// <summary>
    /// The connection modes that the connector supports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorModes")]
    public IReadOnlyList<string>? ConnectorModes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("authenticationConfig")]
    public AuthenticationConfig? AuthenticationConfig { get; init; }

    /// <summary>
    /// The required connector runtime settings.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorRuntimeSettings")]
    public IReadOnlyList<ConnectorRuntimeSetting>? ConnectorRuntimeSettings { get; init; }

    /// <summary>
    /// A list of API versions that are supported by the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supportedApiVersions")]
    public IReadOnlyList<string>? SupportedApiVersions { get; init; }

    /// <summary>
    /// A list of operators supported by the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supportedOperators")]
    public IReadOnlyList<SupportedOperator>? SupportedOperators { get; init; }

    /// <summary>
    /// A list of write operations supported by the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supportedWriteOperations")]
    public IReadOnlyList<SupportedWriteOperation>? SupportedWriteOperations { get; init; }

    /// <summary>
    /// The provisioning type used to register the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorProvisioningType")]
    public ConnectorProvisioningType? ConnectorProvisioningType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("connectorProvisioningConfig")]
    public ConnectorProvisioningConfig? ConnectorProvisioningConfig { get; init; }

    /// <summary>
    /// Logo URL of the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logoURL")]
    public string? LogoUrl { get; init; }

    /// <summary>
    /// The date on which the connector was registered.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("registeredAt")]
    public DateTimeOffset? RegisteredAt { get; init; }

    /// <summary>
    /// Information about who registered the connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("registeredBy")]
    public string? RegisteredBy { get; init; }

    /// <summary>
    /// The data transfer types that the connector supports. RECORD Structured records. FILE Files or binary data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supportedDataTransferTypes")]
    public IReadOnlyList<SupportedDataTransferType>? SupportedDataTransferTypes { get; init; }

    /// <summary>
    /// The APIs of the connector application that Amazon AppFlow can use to transfer your data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supportedDataTransferApis")]
    public IReadOnlyList<DataTransferApi>? SupportedDataTransferApis { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConnectorConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CanUseAsSource.ValueEquals(other.CanUseAsSource)
            && CanUseAsDestination.ValueEquals(other.CanUseAsDestination)
            && SupportedDestinationConnectors.ValueEquals(other.SupportedDestinationConnectors)
            && SupportedSchedulingFrequencies.ValueEquals(other.SupportedSchedulingFrequencies)
            && IsPrivateLinkEnabled.ValueEquals(other.IsPrivateLinkEnabled)
            && IsPrivateLinkEndpointUrlRequired.ValueEquals(other.IsPrivateLinkEndpointUrlRequired)
            && SupportedTriggerTypes.ValueEquals(other.SupportedTriggerTypes)
            && ConnectorMetadata.ValueEquals(other.ConnectorMetadata)
            && ConnectorType.ValueEquals(other.ConnectorType)
            && ConnectorLabel.ValueEquals(other.ConnectorLabel)
            && ConnectorDescription.ValueEquals(other.ConnectorDescription)
            && ConnectorOwner.ValueEquals(other.ConnectorOwner)
            && ConnectorName.ValueEquals(other.ConnectorName)
            && ConnectorVersion.ValueEquals(other.ConnectorVersion)
            && ConnectorArn.ValueEquals(other.ConnectorArn)
            && ConnectorModes.ValueEquals(other.ConnectorModes)
            && AuthenticationConfig.ValueEquals(other.AuthenticationConfig)
            && ConnectorRuntimeSettings.ValueEquals(other.ConnectorRuntimeSettings)
            && SupportedApiVersions.ValueEquals(other.SupportedApiVersions)
            && SupportedOperators.ValueEquals(other.SupportedOperators)
            && SupportedWriteOperations.ValueEquals(other.SupportedWriteOperations)
            && ConnectorProvisioningType.ValueEquals(other.ConnectorProvisioningType)
            && ConnectorProvisioningConfig.ValueEquals(other.ConnectorProvisioningConfig)
            && LogoUrl.ValueEquals(other.LogoUrl)
            && RegisteredAt.ValueEquals(other.RegisteredAt)
            && RegisteredBy.ValueEquals(other.RegisteredBy)
            && SupportedDataTransferTypes.ValueEquals(other.SupportedDataTransferTypes)
            && SupportedDataTransferApis.ValueEquals(other.SupportedDataTransferApis)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CanUseAsSource);
        hash.AddValue(CanUseAsDestination);
        hash.AddValue(SupportedDestinationConnectors);
        hash.AddValue(SupportedSchedulingFrequencies);
        hash.AddValue(IsPrivateLinkEnabled);
        hash.AddValue(IsPrivateLinkEndpointUrlRequired);
        hash.AddValue(SupportedTriggerTypes);
        hash.AddValue(ConnectorMetadata);
        hash.AddValue(ConnectorType);
        hash.AddValue(ConnectorLabel);
        hash.AddValue(ConnectorDescription);
        hash.AddValue(ConnectorOwner);
        hash.AddValue(ConnectorName);
        hash.AddValue(ConnectorVersion);
        hash.AddValue(ConnectorArn);
        hash.AddValue(ConnectorModes);
        hash.AddValue(AuthenticationConfig);
        hash.AddValue(ConnectorRuntimeSettings);
        hash.AddValue(SupportedApiVersions);
        hash.AddValue(SupportedOperators);
        hash.AddValue(SupportedWriteOperations);
        hash.AddValue(ConnectorProvisioningType);
        hash.AddValue(ConnectorProvisioningConfig);
        hash.AddValue(LogoUrl);
        hash.AddValue(RegisteredAt);
        hash.AddValue(RegisteredBy);
        hash.AddValue(SupportedDataTransferTypes);
        hash.AddValue(SupportedDataTransferApis);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
