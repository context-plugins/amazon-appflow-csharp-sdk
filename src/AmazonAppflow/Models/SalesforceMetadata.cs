using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record SalesforceMetadata
{
    /// <summary>
    /// The desired authorization scope for the Salesforce account.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oAuthScopes")]
    public IReadOnlyList<string>? OAuthScopes { get; init; }

    /// <summary>
    /// The Salesforce APIs that you can have Amazon AppFlow use when your flows transfers data to or from Salesforce.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataTransferApis")]
    public IReadOnlyList<DataTransferApiSalesforceMetadata>? DataTransferApis { get; init; }

    /// <summary>
    /// The OAuth 2.0 grant types that Amazon AppFlow can use when it requests an access token from Salesforce. Amazon AppFlow requires an access token each time it attempts to access your Salesforce records. AUTHORIZATION_CODE Amazon AppFlow passes an authorization code when it requests the access token from Salesforce. Amazon AppFlow receives the authorization code from Salesforce after you log in to your Salesforce account and authorize Amazon AppFlow to access your records. JWT_BEARER Amazon AppFlow passes a JSON web token (JWT) when it requests the access token from Salesforce. You provide the JW
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("oauth2GrantTypesSupported")]
    public IReadOnlyList<Oauth2GrantTypesSupported>? Oauth2GrantTypesSupported { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(SalesforceMetadata? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OAuthScopes.ValueEquals(other.OAuthScopes)
            && DataTransferApis.ValueEquals(other.DataTransferApis)
            && Oauth2GrantTypesSupported.ValueEquals(other.Oauth2GrantTypesSupported)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OAuthScopes);
        hash.AddValue(DataTransferApis);
        hash.AddValue(Oauth2GrantTypesSupported);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
