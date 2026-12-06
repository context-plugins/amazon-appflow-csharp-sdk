using AmazonAppflow.Models;

namespace AmazonAppflow.Requests.Connectors;

/// <summary>
/// The inputs of the ListConnectors operation.
/// </summary>
public sealed record ListConnectorsOperationRequest
{
    public ListConnectorsRequest? Body { get; init; }
}
