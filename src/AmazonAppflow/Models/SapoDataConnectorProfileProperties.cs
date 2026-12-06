using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record SapoDataConnectorProfileProperties
{
    /// <summary>
    /// The location of the SAPOData resource.
    /// </summary>
    [JsonPropertyName("applicationHostUrl")]
    public required string ApplicationHostUrl
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The application path to catalog service.
    /// </summary>
    [JsonPropertyName("applicationServicePath")]
    public required string ApplicationServicePath
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The port number of the SAPOData instance.
    /// </summary>
    [JsonPropertyName("portNumber")]
    public required int PortNumber { get; init; }

    /// <summary>
    /// The client number for the client creating the connection.
    /// </summary>
    [JsonPropertyName("clientNumber")]
    public required string ClientNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The logon language of SAPOData instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("logonLanguage")]
    public string? LogonLanguage { get; init; }

    /// <summary>
    /// The SAPOData Private Link service name to be used for private data transfers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("privateLinkServiceName")]
    public string? PrivateLinkServiceName { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oAuthProperties")]
    public OAuthProperties? OAuthProperties { get; init; }

    /// <summary>
    /// If you set this parameter to true, Amazon AppFlow bypasses the single sign-on (SSO) settings in your SAP account when it accesses your SAP OData instance. Whether you need this option depends on the types of credentials that you applied to your SAP OData connection profile. If your profile uses basic authentication credentials, SAP SSO can prevent Amazon AppFlow from connecting to your account with your username and password. In this case, bypassing SSO makes it possible for Amazon AppFlow to connect successfully. However, if your profile uses OAuth credentials, this parameter has no affect.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disableSSO")]
    public bool? DisableSso { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
