using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models.Enums;

namespace AmazonAppflow.Models;

public record DescribeFlowResponse
{
    /// <summary>
    /// The flow's Amazon Resource Name (ARN).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flowArn")]
    public string? FlowArn { get; init; }

    /// <summary>
    /// A description of the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The specified name of the flow. Spaces are not allowed. Use underscores (_) or hyphens (-) only.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flowName")]
    public string? FlowName { get; init; }

    /// <summary>
    /// The ARN (Amazon Resource Name) of the Key Management Service (KMS) key you provide for encryption. This is required if you do not want to use the Amazon AppFlow-managed KMS key. If you don't provide anything here, Amazon AppFlow uses the Amazon AppFlow-managed KMS key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsArn")]
    public string? KmsArn { get; init; }

    /// <summary>
    /// Indicates the current status of the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flowStatus")]
    public FlowStatus? FlowStatus { get; init; }

    /// <summary>
    /// Contains an error message if the flow status is in a suspended or error state. This applies only to scheduled or event-triggered flows.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flowStatusMessage")]
    public string? FlowStatusMessage { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sourceFlowConfig")]
    public SourceFlowConfig? SourceFlowConfig { get; init; }

    /// <summary>
    /// The configuration that controls how Amazon AppFlow transfers data to the destination connector.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("destinationFlowConfigList")]
    public IReadOnlyList<DestinationFlowConfig>? DestinationFlowConfigList { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastRunExecutionDetails")]
    public ExecutionDetails? LastRunExecutionDetails { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("triggerConfig")]
    public TriggerConfig? TriggerConfig { get; init; }

    /// <summary>
    /// A list of tasks that Amazon AppFlow performs while transferring the data in the flow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tasks")]
    public IReadOnlyList<TaskModel>? Tasks { get; init; }

    /// <summary>
    /// Specifies when the flow was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdAt")]
    public DateTimeOffset? CreatedAt { get; init; }

    /// <summary>
    /// Specifies when the flow was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedAt")]
    public DateTimeOffset? LastUpdatedAt { get; init; }

    /// <summary>
    /// The ARN of the user who created the flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdBy")]
    public string? CreatedBy { get; init; }

    /// <summary>
    /// Specifies the user name of the account that performed the most recent update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedBy")]
    public string? LastUpdatedBy { get; init; }

    /// <summary>
    /// The tags used to organize, track, or control access for your flow.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadataCatalogConfig")]
    public MetadataCatalogConfig? MetadataCatalogConfig { get; init; }

    /// <summary>
    /// Describes the metadata catalog, metadata table, and data partitions that Amazon AppFlow used for the associated flow run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastRunMetadataCatalogDetails")]
    public IReadOnlyList<MetadataCatalogDetail>? LastRunMetadataCatalogDetails { get; init; }

    /// <summary>
    /// The version number of your data schema. Amazon AppFlow assigns this version number. The version number increases by one when you change any of the following settings in your flow configuration: Source-to-destination field mappings Field data types Partition keys
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schemaVersion")]
    public int? SchemaVersion { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeFlowResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FlowArn.ValueEquals(other.FlowArn)
            && Description.ValueEquals(other.Description)
            && FlowName.ValueEquals(other.FlowName)
            && KmsArn.ValueEquals(other.KmsArn)
            && FlowStatus.ValueEquals(other.FlowStatus)
            && FlowStatusMessage.ValueEquals(other.FlowStatusMessage)
            && SourceFlowConfig.ValueEquals(other.SourceFlowConfig)
            && DestinationFlowConfigList.ValueEquals(other.DestinationFlowConfigList)
            && LastRunExecutionDetails.ValueEquals(other.LastRunExecutionDetails)
            && TriggerConfig.ValueEquals(other.TriggerConfig)
            && Tasks.ValueEquals(other.Tasks)
            && CreatedAt.ValueEquals(other.CreatedAt)
            && LastUpdatedAt.ValueEquals(other.LastUpdatedAt)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && LastUpdatedBy.ValueEquals(other.LastUpdatedBy)
            && Tags.ValueEquals(other.Tags)
            && MetadataCatalogConfig.ValueEquals(other.MetadataCatalogConfig)
            && LastRunMetadataCatalogDetails.ValueEquals(other.LastRunMetadataCatalogDetails)
            && SchemaVersion.ValueEquals(other.SchemaVersion)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FlowArn);
        hash.AddValue(Description);
        hash.AddValue(FlowName);
        hash.AddValue(KmsArn);
        hash.AddValue(FlowStatus);
        hash.AddValue(FlowStatusMessage);
        hash.AddValue(SourceFlowConfig);
        hash.AddValue(DestinationFlowConfigList);
        hash.AddValue(LastRunExecutionDetails);
        hash.AddValue(TriggerConfig);
        hash.AddValue(Tasks);
        hash.AddValue(CreatedAt);
        hash.AddValue(LastUpdatedAt);
        hash.AddValue(CreatedBy);
        hash.AddValue(LastUpdatedBy);
        hash.AddValue(Tags);
        hash.AddValue(MetadataCatalogConfig);
        hash.AddValue(LastRunMetadataCatalogDetails);
        hash.AddValue(SchemaVersion);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
