using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record CustomerProfilesDestinationProperties
{
    /// <summary>
    /// The unique name of the Connect Customer Customer Profiles domain.
    /// </summary>
    [JsonPropertyName("domainName")]
    public required string DomainName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The object specified in the Connect Customer Customer Profiles flow destination.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objectTypeName")]
    public string? ObjectTypeName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
