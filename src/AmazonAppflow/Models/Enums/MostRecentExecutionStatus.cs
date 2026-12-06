using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// Specifies the status of the most recent flow run.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MostRecentExecutionStatus>))]
public sealed class MostRecentExecutionStatus : OpenStringEnum<MostRecentExecutionStatus>
{
    private MostRecentExecutionStatus(string value) : base(value)
    {
    }

    public static readonly MostRecentExecutionStatus InProgress = new("InProgress");

    public static readonly MostRecentExecutionStatus Successful = new("Successful");

    public static readonly MostRecentExecutionStatus Error = new("Error");

    public static readonly MostRecentExecutionStatus CancelStarted = new("CancelStarted");

    public static readonly MostRecentExecutionStatus Canceled = new("Canceled");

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
