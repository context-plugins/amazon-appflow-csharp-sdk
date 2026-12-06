using AmazonAppflow.Models;

namespace AmazonAppflow.Requests.Flows;

/// <summary>
/// The inputs of the StartFlow operation.
/// </summary>
public sealed record StartFlowOperationRequest
{
    public StartFlowRequest? Body { get; init; }
}
