using AmazonAppflow.Models;

namespace AmazonAppflow.Requests.Connectors;

/// <summary>
/// The inputs of the DescribeConnectors operation.
/// </summary>
public sealed record DescribeConnectorsOperationRequest
{
    public DescribeConnectorsRequest? Body { get; init; }
}
