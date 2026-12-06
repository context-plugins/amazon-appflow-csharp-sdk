using AmazonAppflow.Models;

namespace AmazonAppflow.Requests.Flows;

/// <summary>
/// The inputs of the ListFlows operation.
/// </summary>
public sealed record ListFlowsOperationRequest
{
    public ListFlowsRequest? Body { get; init; }
}
