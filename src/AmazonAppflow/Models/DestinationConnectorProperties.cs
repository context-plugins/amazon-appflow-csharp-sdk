using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record DestinationConnectorProperties
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Redshift")]
    public RedshiftDestinationProperties? Redshift { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3")]
    public S3DestinationProperties? S3 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Salesforce")]
    public SalesforceDestinationProperties? Salesforce { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Snowflake")]
    public SnowflakeDestinationProperties? Snowflake { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventBridge")]
    public EventBridgeDestinationProperties? EventBridge { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LookoutMetrics")]
    public IReadOnlyDictionary<string, JsonElement>? LookoutMetrics
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Upsolver")]
    public UpsolverDestinationProperties? Upsolver { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Honeycode")]
    public HoneycodeDestinationProperties? Honeycode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerProfiles")]
    public CustomerProfilesDestinationProperties? CustomerProfiles { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Zendesk")]
    public ZendeskDestinationProperties? Zendesk { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marketo")]
    public MarketoDestinationProperties? Marketo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomConnector")]
    public CustomConnectorDestinationProperties? CustomConnector { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SAPOData")]
    public SapoDataDestinationProperties? SapoData { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DestinationConnectorProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Redshift.ValueEquals(other.Redshift)
            && S3.ValueEquals(other.S3)
            && Salesforce.ValueEquals(other.Salesforce)
            && Snowflake.ValueEquals(other.Snowflake)
            && EventBridge.ValueEquals(other.EventBridge)
            && LookoutMetrics.ValueEquals(other.LookoutMetrics)
            && Upsolver.ValueEquals(other.Upsolver)
            && Honeycode.ValueEquals(other.Honeycode)
            && CustomerProfiles.ValueEquals(other.CustomerProfiles)
            && Zendesk.ValueEquals(other.Zendesk)
            && Marketo.ValueEquals(other.Marketo)
            && CustomConnector.ValueEquals(other.CustomConnector)
            && SapoData.ValueEquals(other.SapoData)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Redshift);
        hash.AddValue(S3);
        hash.AddValue(Salesforce);
        hash.AddValue(Snowflake);
        hash.AddValue(EventBridge);
        hash.AddValue(LookoutMetrics);
        hash.AddValue(Upsolver);
        hash.AddValue(Honeycode);
        hash.AddValue(CustomerProfiles);
        hash.AddValue(Zendesk);
        hash.AddValue(Marketo);
        hash.AddValue(CustomConnector);
        hash.AddValue(SapoData);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
