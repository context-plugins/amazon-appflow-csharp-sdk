using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record ExecutionResult
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorInfo")]
    public ErrorInfo? ErrorInfo { get; init; }

    /// <summary>
    /// The total number of bytes processed by the flow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bytesProcessed")]
    public int? BytesProcessed { get; init; }

    /// <summary>
    /// The total number of bytes written as a result of the flow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bytesWritten")]
    public int? BytesWritten { get; init; }

    /// <summary>
    /// The number of records processed in the flow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recordsProcessed")]
    public int? RecordsProcessed { get; init; }

    /// <summary>
    /// The number of processes that Amazon AppFlow ran at the same time when it retrieved your data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numParallelProcesses")]
    public int? NumParallelProcesses { get; init; }

    /// <summary>
    /// The maximum number of records that Amazon AppFlow receives in each page of the response from your SAP application.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxPageSize")]
    public int? MaxPageSize { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
