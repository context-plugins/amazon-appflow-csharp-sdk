using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// Indicates whether custom parameter is used with TokenUrl or AuthUrl.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum TokenUrl = new("TOKEN_URL");

    public static readonly TypeEnum AuthUrl = new("AUTH_URL");

    public TResult Match<TResult>(Func<TResult> onTokenUrl, Func<TResult> onAuthUrl, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TokenUrl => onTokenUrl(),
            _ when this == AuthUrl => onAuthUrl(),
            _ => otherwise(Value)
        };

    public void Match(Action onTokenUrl, Action onAuthUrl, Action<string> otherwise)
    {
        if (this == TokenUrl) onTokenUrl();
        else if (this == AuthUrl) onAuthUrl();
        else otherwise(Value);
    }
}
