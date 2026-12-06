using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// Specifies the source connector type, such as Salesforce, Amazon S3, Amplitude, and so on.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SourceConnectorType>))]
public sealed class SourceConnectorType : OpenStringEnum<SourceConnectorType>
{
    private SourceConnectorType(string value) : base(value)
    {
    }

    public static readonly SourceConnectorType Salesforce = new("Salesforce");

    public static readonly SourceConnectorType Singular = new("Singular");

    public static readonly SourceConnectorType Slack = new("Slack");

    public static readonly SourceConnectorType Redshift = new("Redshift");

    public static readonly SourceConnectorType S3 = new("S3");

    public static readonly SourceConnectorType Marketo = new("Marketo");

    public static readonly SourceConnectorType Googleanalytics = new("Googleanalytics");

    public static readonly SourceConnectorType Zendesk = new("Zendesk");

    public static readonly SourceConnectorType Servicenow = new("Servicenow");

    public static readonly SourceConnectorType Datadog = new("Datadog");

    public static readonly SourceConnectorType Trendmicro = new("Trendmicro");

    public static readonly SourceConnectorType Snowflake = new("Snowflake");

    public static readonly SourceConnectorType Dynatrace = new("Dynatrace");

    public static readonly SourceConnectorType Infornexus = new("Infornexus");

    public static readonly SourceConnectorType Amplitude = new("Amplitude");

    public static readonly SourceConnectorType Veeva = new("Veeva");

    public static readonly SourceConnectorType EventBridge = new("EventBridge");

    public static readonly SourceConnectorType LookoutMetrics = new("LookoutMetrics");

    public static readonly SourceConnectorType Upsolver = new("Upsolver");

    public static readonly SourceConnectorType Honeycode = new("Honeycode");

    public static readonly SourceConnectorType CustomerProfiles = new("CustomerProfiles");

    public static readonly SourceConnectorType SapoData = new("SAPOData");

    public static readonly SourceConnectorType CustomConnector = new("CustomConnector");

    public static readonly SourceConnectorType Pardot = new("Pardot");

    public TResult Match<TResult>(Func<TResult> onSalesforce,
        Func<TResult> onSingular,
        Func<TResult> onSlack,
        Func<TResult> onRedshift,
        Func<TResult> onS3,
        Func<TResult> onMarketo,
        Func<TResult> onGoogleanalytics,
        Func<TResult> onZendesk,
        Func<TResult> onServicenow,
        Func<TResult> onDatadog,
        Func<TResult> onTrendmicro,
        Func<TResult> onSnowflake,
        Func<TResult> onDynatrace,
        Func<TResult> onInfornexus,
        Func<TResult> onAmplitude,
        Func<TResult> onVeeva,
        Func<TResult> onEventBridge,
        Func<TResult> onLookoutMetrics,
        Func<TResult> onUpsolver,
        Func<TResult> onHoneycode,
        Func<TResult> onCustomerProfiles,
        Func<TResult> onSapoData,
        Func<TResult> onCustomConnector,
        Func<TResult> onPardot,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Salesforce => onSalesforce(),
            _ when this == Singular => onSingular(),
            _ when this == Slack => onSlack(),
            _ when this == Redshift => onRedshift(),
            _ when this == S3 => onS3(),
            _ when this == Marketo => onMarketo(),
            _ when this == Googleanalytics => onGoogleanalytics(),
            _ when this == Zendesk => onZendesk(),
            _ when this == Servicenow => onServicenow(),
            _ when this == Datadog => onDatadog(),
            _ when this == Trendmicro => onTrendmicro(),
            _ when this == Snowflake => onSnowflake(),
            _ when this == Dynatrace => onDynatrace(),
            _ when this == Infornexus => onInfornexus(),
            _ when this == Amplitude => onAmplitude(),
            _ when this == Veeva => onVeeva(),
            _ when this == EventBridge => onEventBridge(),
            _ when this == LookoutMetrics => onLookoutMetrics(),
            _ when this == Upsolver => onUpsolver(),
            _ when this == Honeycode => onHoneycode(),
            _ when this == CustomerProfiles => onCustomerProfiles(),
            _ when this == SapoData => onSapoData(),
            _ when this == CustomConnector => onCustomConnector(),
            _ when this == Pardot => onPardot(),
            _ => otherwise(Value)
        };

    public void Match(Action onSalesforce,
        Action onSingular,
        Action onSlack,
        Action onRedshift,
        Action onS3,
        Action onMarketo,
        Action onGoogleanalytics,
        Action onZendesk,
        Action onServicenow,
        Action onDatadog,
        Action onTrendmicro,
        Action onSnowflake,
        Action onDynatrace,
        Action onInfornexus,
        Action onAmplitude,
        Action onVeeva,
        Action onEventBridge,
        Action onLookoutMetrics,
        Action onUpsolver,
        Action onHoneycode,
        Action onCustomerProfiles,
        Action onSapoData,
        Action onCustomConnector,
        Action onPardot,
        Action<string> otherwise)
    {
        if (this == Salesforce) onSalesforce();
        else if (this == Singular) onSingular();
        else if (this == Slack) onSlack();
        else if (this == Redshift) onRedshift();
        else if (this == S3) onS3();
        else if (this == Marketo) onMarketo();
        else if (this == Googleanalytics) onGoogleanalytics();
        else if (this == Zendesk) onZendesk();
        else if (this == Servicenow) onServicenow();
        else if (this == Datadog) onDatadog();
        else if (this == Trendmicro) onTrendmicro();
        else if (this == Snowflake) onSnowflake();
        else if (this == Dynatrace) onDynatrace();
        else if (this == Infornexus) onInfornexus();
        else if (this == Amplitude) onAmplitude();
        else if (this == Veeva) onVeeva();
        else if (this == EventBridge) onEventBridge();
        else if (this == LookoutMetrics) onLookoutMetrics();
        else if (this == Upsolver) onUpsolver();
        else if (this == Honeycode) onHoneycode();
        else if (this == CustomerProfiles) onCustomerProfiles();
        else if (this == SapoData) onSapoData();
        else if (this == CustomConnector) onCustomConnector();
        else if (this == Pardot) onPardot();
        else otherwise(Value);
    }
}
