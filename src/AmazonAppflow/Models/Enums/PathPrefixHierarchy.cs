using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<PathPrefixHierarchy>))]
public sealed class PathPrefixHierarchy : OpenStringEnum<PathPrefixHierarchy>
{
    private PathPrefixHierarchy(string value) : base(value)
    {
    }

    public static readonly PathPrefixHierarchy ExecutionId = new("EXECUTION_ID");

    public static readonly PathPrefixHierarchy SchemaVersion = new("SCHEMA_VERSION");

    public TResult Match<TResult>(Func<TResult> onExecutionId,
        Func<TResult> onSchemaVersion,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ExecutionId => onExecutionId(),
            _ when this == SchemaVersion => onSchemaVersion(),
            _ => otherwise(Value)
        };

    public void Match(Action onExecutionId, Action onSchemaVersion, Action<string> otherwise)
    {
        if (this == ExecutionId) onExecutionId();
        else if (this == SchemaVersion) onSchemaVersion();
        else otherwise(Value);
    }
}
