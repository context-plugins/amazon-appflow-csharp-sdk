using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// The OAuth 2.0 grant type used by connector for OAuth 2.0 authentication.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OAuth2GrantType>))]
public sealed class OAuth2GrantType : OpenStringEnum<OAuth2GrantType>
{
    private OAuth2GrantType(string value) : base(value)
    {
    }

    public static readonly OAuth2GrantType ClientCredentials = new("CLIENT_CREDENTIALS");

    public static readonly OAuth2GrantType AuthorizationCode = new("AUTHORIZATION_CODE");

    public static readonly OAuth2GrantType JwtBearer = new("JWT_BEARER");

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
