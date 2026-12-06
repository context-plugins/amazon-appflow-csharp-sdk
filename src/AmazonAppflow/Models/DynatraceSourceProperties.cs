using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record DynatraceSourceProperties
{
    /// <summary>
    /// The object specified in the Dynatrace flow source.
    /// </summary>
    [JsonPropertyName("object")]
    public required string Object
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
