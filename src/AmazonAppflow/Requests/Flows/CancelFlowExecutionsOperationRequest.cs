using AmazonAppflow.Models;

namespace AmazonAppflow.Requests.Flows;

/// <summary>
/// The inputs of the CancelFlowExecutions operation.
/// </summary>
public sealed record CancelFlowExecutionsOperationRequest
{
    public CancelFlowExecutionsRequest? Body { get; init; }
}
