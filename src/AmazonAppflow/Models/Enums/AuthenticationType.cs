using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// The authentication type that the custom connector uses for authenticating while creating a connector profile.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AuthenticationType>))]
public sealed class AuthenticationType : OpenStringEnum<AuthenticationType>
{
    private AuthenticationType(string value) : base(value)
    {
    }

    public static readonly AuthenticationType Oauth2 = new("OAUTH2");

    public static readonly AuthenticationType Apikey = new("APIKEY");

    public static readonly AuthenticationType Basic = new("BASIC");

    public static readonly AuthenticationType Custom = new("CUSTOM");

    public TResult Match<TResult>(Func<TResult> onOauth2,
        Func<TResult> onApikey,
        Func<TResult> onBasic,
        Func<TResult> onCustom,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Oauth2 => onOauth2(),
            _ when this == Apikey => onApikey(),
            _ when this == Basic => onBasic(),
            _ when this == Custom => onCustom(),
            _ => otherwise(Value)
        };

    public void Match(Action onOauth2, Action onApikey, Action onBasic, Action onCustom, Action<string> otherwise)
    {
        if (this == Oauth2) onOauth2();
        else if (this == Apikey) onApikey();
        else if (this == Basic) onBasic();
        else if (this == Custom) onCustom();
        else otherwise(Value);
    }
}
