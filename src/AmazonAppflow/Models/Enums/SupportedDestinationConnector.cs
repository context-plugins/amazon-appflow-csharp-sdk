using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SupportedDestinationConnector>))]
public sealed class SupportedDestinationConnector : OpenStringEnum<SupportedDestinationConnector>
{
    private SupportedDestinationConnector(string value) : base(value)
    {
    }

    public static readonly SupportedDestinationConnector Salesforce = new("Salesforce");

    public static readonly SupportedDestinationConnector Singular = new("Singular");

    public static readonly SupportedDestinationConnector Slack = new("Slack");

    public static readonly SupportedDestinationConnector Redshift = new("Redshift");

    public static readonly SupportedDestinationConnector S3 = new("S3");

    public static readonly SupportedDestinationConnector Marketo = new("Marketo");

    public static readonly SupportedDestinationConnector Googleanalytics = new("Googleanalytics");

    public static readonly SupportedDestinationConnector Zendesk = new("Zendesk");

    public static readonly SupportedDestinationConnector Servicenow = new("Servicenow");

    public static readonly SupportedDestinationConnector Datadog = new("Datadog");

    public static readonly SupportedDestinationConnector Trendmicro = new("Trendmicro");

    public static readonly SupportedDestinationConnector Snowflake = new("Snowflake");

    public static readonly SupportedDestinationConnector Dynatrace = new("Dynatrace");

    public static readonly SupportedDestinationConnector Infornexus = new("Infornexus");

    public static readonly SupportedDestinationConnector Amplitude = new("Amplitude");

    public static readonly SupportedDestinationConnector Veeva = new("Veeva");

    public static readonly SupportedDestinationConnector EventBridge = new("EventBridge");

    public static readonly SupportedDestinationConnector LookoutMetrics = new("LookoutMetrics");

    public static readonly SupportedDestinationConnector Upsolver = new("Upsolver");

    public static readonly SupportedDestinationConnector Honeycode = new("Honeycode");

    public static readonly SupportedDestinationConnector CustomerProfiles = new("CustomerProfiles");

    public static readonly SupportedDestinationConnector SapoData = new("SAPOData");

    public static readonly SupportedDestinationConnector CustomConnector = new("CustomConnector");

    public static readonly SupportedDestinationConnector Pardot = new("Pardot");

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
