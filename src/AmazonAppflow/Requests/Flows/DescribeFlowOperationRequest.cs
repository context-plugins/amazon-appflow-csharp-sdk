using AmazonAppflow.Models;

namespace AmazonAppflow.Requests.Flows;

/// <summary>
/// The inputs of the DescribeFlow operation.
/// </summary>
public sealed record DescribeFlowOperationRequest
{
    public DescribeFlowRequest? Body { get; init; }
}
