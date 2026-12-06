using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// Specifies the OAuth 2.0 grant type that Amazon AppFlow uses when it requests an access token from Salesforce. Amazon AppFlow requires an access token each time it attempts to access your Salesforce records. You can specify one of the following values: AUTHORIZATION_CODE Amazon AppFlow passes an authorization code when it requests the access token from Salesforce. Amazon AppFlow receives the authorization code from Salesforce after you log in to your Salesforce account and authorize Amazon AppFlow to access your records. JWT_BEARER Amazon AppFlow passes a JSON web token (JWT) when it requests t
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OAuth2GrantTypeSalesforceConnectorProfileCredentials>))]
public sealed class OAuth2GrantTypeSalesforceConnectorProfileCredentials : OpenStringEnum<OAuth2GrantTypeSalesforceConnectorProfileCredentials>
{
    private OAuth2GrantTypeSalesforceConnectorProfileCredentials(string value) : base(value)
    {
    }

    public static readonly OAuth2GrantTypeSalesforceConnectorProfileCredentials ClientCredentials = new(
        "CLIENT_CREDENTIALS");

    public static readonly OAuth2GrantTypeSalesforceConnectorProfileCredentials AuthorizationCode = new(
        "AUTHORIZATION_CODE");

    public static readonly OAuth2GrantTypeSalesforceConnectorProfileCredentials JwtBearer = new("JWT_BEARER");

    public TResult Match<TResult>(Func<TResult> onClientCredentials,
        Func<TResult> onAuthorizationCode,
        Func<TResult> onJwtBearer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ClientCredentials => onClientCredentials(),
            _ when this == AuthorizationCode => onAuthorizationCode(),
            _ when this == JwtBearer => onJwtBearer(),
            _ => otherwise(Value)
        };

    public void Match(Action onClientCredentials,
        Action onAuthorizationCode,
        Action onJwtBearer,
        Action<string> otherwise)
    {
        if (this == ClientCredentials) onClientCredentials();
        else if (this == AuthorizationCode) onAuthorizationCode();
        else if (this == JwtBearer) onJwtBearer();
        else otherwise(Value);
    }
}
