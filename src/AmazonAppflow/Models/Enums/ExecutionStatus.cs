using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// Specifies the flow run status and whether it is in progress, has completed successfully, or has failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ExecutionStatus>))]
public sealed class ExecutionStatus : OpenStringEnum<ExecutionStatus>
{
    private ExecutionStatus(string value) : base(value)
    {
    }

    public static readonly ExecutionStatus InProgress = new("InProgress");

    public static readonly ExecutionStatus Successful = new("Successful");

    public static readonly ExecutionStatus Error = new("Error");

    public static readonly ExecutionStatus CancelStarted = new("CancelStarted");

    public static readonly ExecutionStatus Canceled = new("Canceled");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onSuccessful,
        Func<TResult> onError,
        Func<TResult> onCancelStarted,
        Func<TResult> onCanceled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Successful => onSuccessful(),
            _ when this == Error => onError(),
            _ when this == CancelStarted => onCancelStarted(),
            _ when this == Canceled => onCanceled(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onSuccessful,
        Action onError,
        Action onCancelStarted,
        Action onCanceled,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Successful) onSuccessful();
        else if (this == Error) onError();
        else if (this == CancelStarted) onCancelStarted();
        else if (this == Canceled) onCanceled();
        else otherwise(Value);
    }
}
