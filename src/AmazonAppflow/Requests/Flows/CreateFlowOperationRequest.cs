using AmazonAppflow.Models;

namespace AmazonAppflow.Requests.Flows;

/// <summary>
/// The inputs of the CreateFlow operation.
/// </summary>
public sealed record CreateFlowOperationRequest
{
    public CreateFlowRequest? Body { get; init; }
}
