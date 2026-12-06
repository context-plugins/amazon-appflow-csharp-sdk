using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Oauth2GrantTypesSupported>))]
public sealed class Oauth2GrantTypesSupported : OpenStringEnum<Oauth2GrantTypesSupported>
{
    private Oauth2GrantTypesSupported(string value) : base(value)
    {
    }

    public static readonly Oauth2GrantTypesSupported ClientCredentials = new("CLIENT_CREDENTIALS");

    public static readonly Oauth2GrantTypesSupported AuthorizationCode = new("AUTHORIZATION_CODE");

    public static readonly Oauth2GrantTypesSupported JwtBearer = new("JWT_BEARER");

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
