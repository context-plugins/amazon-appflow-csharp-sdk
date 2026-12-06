using AmazonAppflow.Models;

namespace AmazonAppflow.Requests.Flows;

/// <summary>
/// The inputs of the DescribeFlowExecutionRecords operation.
/// </summary>
public sealed record DescribeFlowExecutionRecordsOperationRequest
{
    public DescribeFlowExecutionRecordsRequest? Body { get; init; }
}
