using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record ConnectorProfileProperties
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
    public DatadogConnectorProfileProperties? Datadog { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Dynatrace")]
    public DynatraceConnectorProfileProperties? Dynatrace { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoogleAnalytics")]
    public IReadOnlyDictionary<string, JsonElement>? GoogleAnalytics
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Honeycode")]
    public IReadOnlyDictionary<string, JsonElement>? Honeycode
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InforNexus")]
    public InforNexusConnectorProfileProperties? InforNexus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marketo")]
    public MarketoConnectorProfileProperties? Marketo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Redshift")]
    public RedshiftConnectorProfileProperties? Redshift { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Salesforce")]
    public SalesforceConnectorProfileProperties? Salesforce { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceNow")]
    public ServiceNowConnectorProfileProperties? ServiceNow { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Singular")]
    public IReadOnlyDictionary<string, JsonElement>? Singular
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Slack")]
    public SlackConnectorProfileProperties? Slack { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Snowflake")]
    public SnowflakeConnectorProfileProperties? Snowflake { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Trendmicro")]
    public IReadOnlyDictionary<string, JsonElement>? Trendmicro
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Veeva")]
    public VeevaConnectorProfileProperties? Veeva { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Zendesk")]
    public ZendeskConnectorProfileProperties? Zendesk { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SAPOData")]
    public SapoDataConnectorProfileProperties? SapoData { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomConnector")]
    public CustomConnectorProfileProperties? CustomConnector { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Pardot")]
    public PardotConnectorProfileProperties? Pardot { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ConnectorProfileProperties? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Amplitude.ValueEquals(other.Amplitude)
            && Datadog.ValueEquals(other.Datadog)
            && Dynatrace.ValueEquals(other.Dynatrace)
            && GoogleAnalytics.ValueEquals(other.GoogleAnalytics)
            && Honeycode.ValueEquals(other.Honeycode)
            && InforNexus.ValueEquals(other.InforNexus)
            && Marketo.ValueEquals(other.Marketo)
            && Redshift.ValueEquals(other.Redshift)
            && Salesforce.ValueEquals(other.Salesforce)
            && ServiceNow.ValueEquals(other.ServiceNow)
            && Singular.ValueEquals(other.Singular)
            && Slack.ValueEquals(other.Slack)
            && Snowflake.ValueEquals(other.Snowflake)
            && Trendmicro.ValueEquals(other.Trendmicro)
            && Veeva.ValueEquals(other.Veeva)
            && Zendesk.ValueEquals(other.Zendesk)
            && SapoData.ValueEquals(other.SapoData)
            && CustomConnector.ValueEquals(other.CustomConnector)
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
        hash.AddValue(Honeycode);
        hash.AddValue(InforNexus);
        hash.AddValue(Marketo);
        hash.AddValue(Redshift);
        hash.AddValue(Salesforce);
        hash.AddValue(ServiceNow);
        hash.AddValue(Singular);
        hash.AddValue(Slack);
        hash.AddValue(Snowflake);
        hash.AddValue(Trendmicro);
        hash.AddValue(Veeva);
        hash.AddValue(Zendesk);
        hash.AddValue(SapoData);
        hash.AddValue(CustomConnector);
        hash.AddValue(Pardot);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
