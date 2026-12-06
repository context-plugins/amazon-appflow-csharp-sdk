using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record VeevaSourceProperties
{
    /// <summary>
    /// The object specified in the Veeva flow source.
    /// </summary>
    [JsonPropertyName("object")]
    public required string Object
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The document type specified in the Veeva document extract flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("documentType")]
    public string? DocumentType { get; init; }

    /// <summary>
    /// Boolean value to include source files in Veeva document extract flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeSourceFiles")]
    public bool? IncludeSourceFiles { get; init; }

    /// <summary>
    /// Boolean value to include file renditions in Veeva document extract flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeRenditions")]
    public bool? IncludeRenditions { get; init; }

    /// <summary>
    /// Boolean value to include All Versions of files in Veeva document extract flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeAllVersions")]
    public bool? IncludeAllVersions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
