using System;
using System.Text.Json.Serialization;
using AmazonAppflow.Core.Enum;

namespace AmazonAppflow.Models.Enums;

/// <summary>
/// Indicates the status of the registration attempt from Amazon AppFlow.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonAppflowFlowsApi>))]
public sealed class StatusAmazonAppflowFlowsApi : OpenStringEnum<StatusAmazonAppflowFlowsApi>
{
    private StatusAmazonAppflowFlowsApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonAppflowFlowsApi InProgress = new("InProgress");

    public static readonly StatusAmazonAppflowFlowsApi Successful = new("Successful");

    public static readonly StatusAmazonAppflowFlowsApi Error = new("Error");

    public static readonly StatusAmazonAppflowFlowsApi CancelStarted = new("CancelStarted");

    public static readonly StatusAmazonAppflowFlowsApi Canceled = new("Canceled");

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
