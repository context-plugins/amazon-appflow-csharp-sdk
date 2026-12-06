using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record ConnectorOperator
{
    /// <summary>
    /// The operation to be performed on the provided Amplitude source fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Amplitude")]
    public Amplitude? Amplitude { get; init; }

    /// <summary>
    /// The operation to be performed on the provided Datadog source fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Datadog")]
    public Datadog? Datadog { get; init; }

    /// <summary>
    /// The operation to be performed on the provided Dynatrace source fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Dynatrace")]
    public Dynatrace? Dynatrace { get; init; }

    /// <summary>
    /// The operation to be performed on the provided Google Analytics source fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("GoogleAnalytics")]
    public GoogleAnalytics? GoogleAnalytics { get; init; }

    /// <summary>
    /// The operation to be performed on the provided Infor Nexus source fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InforNexus")]
    public InforNexus? InforNexus { get; init; }

    /// <summary>
    /// The operation to be performed on the provided Marketo source fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Marketo")]
    public Marketo? Marketo { get; init; }

    /// <summary>
    /// The operation to be performed on the provided Amazon S3 source fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("S3")]
    public S3? S3 { get; init; }

    /// <summary>
    /// The operation to be performed on the provided Salesforce source fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Salesforce")]
    public Salesforce? Salesforce { get; init; }

    /// <summary>
    /// The operation to be performed on the provided ServiceNow source fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServiceNow")]
    public ServiceNow? ServiceNow { get; init; }

    /// <summary>
    /// The operation to be performed on the provided Singular source fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Singular")]
    public Singular? Singular { get; init; }

    /// <summary>
    /// The operation to be performed on the provided Slack source fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Slack")]
    public Slack? Slack { get; init; }

    /// <summary>
    /// The operation to be performed on the provided Trend Micro source fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Trendmicro")]
    public Trendmicro? Trendmicro { get; init; }

    /// <summary>
    /// The operation to be performed on the provided Veeva source fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Veeva")]
    public Veeva? Veeva { get; init; }

    /// <summary>
    /// The operation to be performed on the provided Zendesk source fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Zendesk")]
    public Zendesk? Zendesk { get; init; }

    /// <summary>
    /// The operation to be performed on the provided SAPOData source fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SAPOData")]
    public SapoData? SapoData { get; init; }

    /// <summary>
    /// Operators supported by the custom connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomConnector")]
    public CustomConnector? CustomConnector { get; init; }

    /// <summary>
    /// The operation to be performed on the provided Salesforce Pardot source fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Pardot")]
    public Pardot? Pardot { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
