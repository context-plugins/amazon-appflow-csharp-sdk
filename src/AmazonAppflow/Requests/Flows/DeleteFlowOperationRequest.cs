using AmazonAppflow.Models;

namespace AmazonAppflow.Requests.Flows;

/// <summary>
/// The inputs of the DeleteFlow operation.
/// </summary>
public sealed record DeleteFlowOperationRequest
{
    public DeleteFlowRequest? Body { get; init; }
}
