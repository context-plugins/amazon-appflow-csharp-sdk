using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record ScheduledTriggerProperties
{
    /// <summary>
    /// The scheduling expression that determines the rate at which the schedule will run, for example rate(5minutes).
    /// </summary>
    [JsonPropertyName("scheduleExpression")]
    public required string ScheduleExpression
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Specifies whether a scheduled flow has an incremental data transfer or a complete data transfer for each flow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dataPullMode")]
    public DataPullMode? DataPullMode { get; init; }

    /// <summary>
    /// The time at which the scheduled flow starts. The time is formatted as a timestamp that follows the ISO 8601 standard, such as 2022-04-26T13:00:00-07:00.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduleStartTime")]
    public DateTimeOffset? ScheduleStartTime { get; init; }

    /// <summary>
    /// The time at which the scheduled flow ends. The time is formatted as a timestamp that follows the ISO 8601 standard, such as 2022-04-27T13:00:00-07:00.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduleEndTime")]
    public DateTimeOffset? ScheduleEndTime { get; init; }

    /// <summary>
    /// Specifies the time zone used when referring to the dates and times of a scheduled flow, such as America/New_York. This time zone is only a descriptive label. It doesn't affect how Amazon AppFlow interprets the timestamps that you specify to schedule the flow. If you want to schedule a flow by using times in a particular time zone, indicate the time zone as a UTC offset in your timestamps. For example, the UTC offsets for the America/New_York timezone are -04:00 EDT and -05:00 EST.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timezone")]
    public string? Timezone { get; init; }

    /// <summary>
    /// Specifies the optional offset that is added to the time interval for a schedule-triggered flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduleOffset")]
    public int? ScheduleOffset { get; init; }

    /// <summary>
    /// Specifies the date range for the records to import from the connector in the first flow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstExecutionFrom")]
    public DateTimeOffset? FirstExecutionFrom { get; init; }

    /// <summary>
    /// Defines how many times a scheduled flow fails consecutively before Amazon AppFlow deactivates it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flowErrorDeactivationThreshold")]
    public int? FlowErrorDeactivationThreshold { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
