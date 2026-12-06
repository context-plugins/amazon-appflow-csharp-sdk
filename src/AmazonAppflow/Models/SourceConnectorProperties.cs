using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record SourceConnectorProperties
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Amplitude")]
    public AmplitudeSourceProperties? Amplitude { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Datadog")]
    public DatadogSourceProperties? Datadog { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Dynatrace")]
    public DynatraceSourceProperties? Dynatrace { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoogleAnalytics")]
    public GoogleAnalyticsSourceProperties? GoogleAnalytics { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InforNexus")]
    public InforNexusSourceProperties? InforNexus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marketo")]
    public MarketoSourceProperties? Marketo { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3")]
    public S3SourceProperties? S3 { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Salesforce")]
    public SalesforceSourceProperties? Salesforce { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceNow")]
    public ServiceNowSourceProperties? ServiceNow { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Singular")]
    public SingularSourceProperties? Singular { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Slack")]
    public SlackSourceProperties? Slack { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Trendmicro")]
    public TrendmicroSourceProperties? Trendmicro { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Veeva")]
    public VeevaSourceProperties? Veeva { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Zendesk")]
    public ZendeskSourceProperties? Zendesk { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SAPOData")]
    public SapoDataSourceProperties? SapoData { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomConnector")]
    public CustomConnectorSourceProperties? CustomConnector { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Pardot")]
    public PardotSourceProperties? Pardot { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
