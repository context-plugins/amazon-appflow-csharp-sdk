using AmazonAppflow.Models;

namespace AmazonAppflow.Requests.Flows;

/// <summary>
/// The inputs of the StopFlow operation.
/// </summary>
public sealed record StopFlowOperationRequest
{
    public StopFlowRequest? Body { get; init; }
}
