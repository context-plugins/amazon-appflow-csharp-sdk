using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Extensions;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Models;

public record CreateFlowRequest
{
    /// <summary>
    /// The specified name of the flow. Spaces are not allowed. Use underscores (_) or hyphens (-) only.
    /// </summary>
    [JsonPropertyName("flowName")]
    public required string FlowName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A description of the flow you want to create.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The ARN (Amazon Resource Name) of the Key Management Service (KMS) key you provide for encryption. This is required if you do not want to use the Amazon AppFlow-managed KMS key. If you don't provide anything here, Amazon AppFlow uses the Amazon AppFlow-managed KMS key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kmsArn")]
    public string? KmsArn { get; init; }

    [JsonPropertyName("triggerConfig")]
    public required TriggerConfig TriggerConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("sourceFlowConfig")]
    public required SourceFlowConfig SourceFlowConfig
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The configuration that controls how Amazon AppFlow places data in the destination connector.
    /// </summary>
    [JsonPropertyName("destinationFlowConfigList")]
    public required IReadOnlyList<DestinationFlowConfig> DestinationFlowConfigList
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of tasks that Amazon AppFlow performs while transferring the data in the flow run.
    /// </summary>
    [JsonPropertyName("tasks")]
    public required IReadOnlyList<TaskModel> Tasks
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    /// The clientToken parameter is an idempotency token. It ensures that your CreateFlow request completes only once. You choose the value to pass. For example, if you don't receive a response from your request, you can safely retry the request with the same clientToken parameter value. If you omit a clientToken value, the Amazon Web Services SDK that you are using inserts a value for you. This way, the SDK can safely retry requests multiple times after a network error. You must provide your own value for other use cases. If you specify input parameters that differ from your first request, an error
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateFlowRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FlowName.ValueEquals(other.FlowName)
            && Description.ValueEquals(other.Description)
            && KmsArn.ValueEquals(other.KmsArn)
            && TriggerConfig.ValueEquals(other.TriggerConfig)
            && SourceFlowConfig.ValueEquals(other.SourceFlowConfig)
            && DestinationFlowConfigList.ValueEquals(other.DestinationFlowConfigList)
            && Tasks.ValueEquals(other.Tasks)
            && Tags.ValueEquals(other.Tags)
            && MetadataCatalogConfig.ValueEquals(other.MetadataCatalogConfig)
            && ClientToken.ValueEquals(other.ClientToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FlowName);
        hash.AddValue(Description);
        hash.AddValue(KmsArn);
        hash.AddValue(TriggerConfig);
        hash.AddValue(SourceFlowConfig);
        hash.AddValue(DestinationFlowConfigList);
        hash.AddValue(Tasks);
        hash.AddValue(Tags);
        hash.AddValue(MetadataCatalogConfig);
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
