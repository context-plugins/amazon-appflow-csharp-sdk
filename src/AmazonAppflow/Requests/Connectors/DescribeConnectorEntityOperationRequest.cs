using AmazonAppflow.Models;

namespace AmazonAppflow.Requests.Connectors;

/// <summary>
/// The inputs of the DescribeConnectorEntity operation.
/// </summary>
public sealed record DescribeConnectorEntityOperationRequest
{
    public DescribeConnectorEntityRequest? Body { get; init; }
}
