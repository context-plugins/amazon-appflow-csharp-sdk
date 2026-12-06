using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record ConnectorMetadata
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Amplitude")]
    public IReadOnlyDictionary<string, JsonElement>? Amplitude
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Datadog")]
    public IReadOnlyDictionary<string, JsonElement>? Datadog
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Dynatrace")]
    public IReadOnlyDictionary<string, JsonElement>? Dynatrace
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoogleAnalytics")]
    public GoogleAnalyticsMetadata? GoogleAnalytics { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InforNexus")]
    public IReadOnlyDictionary<string, JsonElement>? InforNexus
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marketo")]
    public IReadOnlyDictionary<string, JsonElement>? Marketo
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Redshift")]
    public IReadOnlyDictionary<string, JsonElement>? Redshift
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3")]
    public IReadOnlyDictionary<string, JsonElement>? S3
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Salesforce")]
    public SalesforceMetadata? Salesforce { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceNow")]
    public IReadOnlyDictionary<string, JsonElement>? ServiceNow
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Singular")]
    public IReadOnlyDictionary<string, JsonElement>? Singular
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Slack")]
    public SlackMetadata? Slack { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Snowflake")]
    public SnowflakeMetadata? Snowflake { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Trendmicro")]
    public IReadOnlyDictionary<string, JsonElement>? Trendmicro
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Veeva")]
    public IReadOnlyDictionary<string, JsonElement>? Veeva
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Zendesk")]
    public ZendeskMetadata? Zendesk { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EventBridge")]
    public IReadOnlyDictionary<string, JsonElement>? EventBridge
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Upsolver")]
    public IReadOnlyDictionary<string, JsonElement>? Upsolver
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerProfiles")]
    public IReadOnlyDictionary<string, JsonElement>? CustomerProfiles
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Honeycode")]
    public HoneycodeMetadata? Honeycode { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SAPOData")]
    public IReadOnlyDictionary<string, JsonElement>? SapoData
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Pardot")]
    public IReadOnlyDictionary<string, JsonElement>? Pardot
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConnectorMetadata? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Amplitude.ValueEquals(other.Amplitude)
            && Datadog.ValueEquals(other.Datadog)
            && Dynatrace.ValueEquals(other.Dynatrace)
            && GoogleAnalytics.ValueEquals(other.GoogleAnalytics)
            && InforNexus.ValueEquals(other.InforNexus)
            && Marketo.ValueEquals(other.Marketo)
            && Redshift.ValueEquals(other.Redshift)
            && S3.ValueEquals(other.S3)
            && Salesforce.ValueEquals(other.Salesforce)
            && ServiceNow.ValueEquals(other.ServiceNow)
            && Singular.ValueEquals(other.Singular)
            && Slack.ValueEquals(other.Slack)
            && Snowflake.ValueEquals(other.Snowflake)
            && Trendmicro.ValueEquals(other.Trendmicro)
            && Veeva.ValueEquals(other.Veeva)
            && Zendesk.ValueEquals(other.Zendesk)
            && EventBridge.ValueEquals(other.EventBridge)
            && Upsolver.ValueEquals(other.Upsolver)
            && CustomerProfiles.ValueEquals(other.CustomerProfiles)
            && Honeycode.ValueEquals(other.Honeycode)
            && SapoData.ValueEquals(other.SapoData)
            && Pardot.ValueEquals(other.Pardot)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Amplitude);
        hash.AddValue(Datadog);
        hash.AddValue(Dynatrace);
        hash.AddValue(GoogleAnalytics);
        hash.AddValue(InforNexus);
        hash.AddValue(Marketo);
        hash.AddValue(Redshift);
        hash.AddValue(S3);
        hash.AddValue(Salesforce);
        hash.AddValue(ServiceNow);
        hash.AddValue(Singular);
        hash.AddValue(Slack);
        hash.AddValue(Snowflake);
        hash.AddValue(Trendmicro);
        hash.AddValue(Veeva);
        hash.AddValue(Zendesk);
        hash.AddValue(EventBridge);
        hash.AddValue(Upsolver);
        hash.AddValue(CustomerProfiles);
        hash.AddValue(Honeycode);
        hash.AddValue(SapoData);
        hash.AddValue(Pardot);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
