using AmazonAppflow.Models;

namespace AmazonAppflow.Requests.Flows;

/// <summary>
/// The inputs of the UpdateFlow operation.
/// </summary>
public sealed record UpdateFlowOperationRequest
{
    public UpdateFlowRequest? Body { get; init; }
}
