using AmazonAppflow.Models;

namespace AmazonAppflow.Requests.Connectors;

/// <summary>
/// The inputs of the DescribeConnectorProfiles operation.
/// </summary>
public sealed record DescribeConnectorProfilesOperationRequest
{
    public DescribeConnectorProfilesRequest? Body { get; init; }
}
