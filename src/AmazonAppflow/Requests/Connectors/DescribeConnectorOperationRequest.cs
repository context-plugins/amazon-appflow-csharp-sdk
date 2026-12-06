using AmazonAppflow.Models;

namespace AmazonAppflow.Requests.Connectors;

/// <summary>
/// The inputs of the DescribeConnector operation.
/// </summary>
public sealed record DescribeConnectorOperationRequest
{
    public DescribeConnectorRequest? Body { get; init; }
}
