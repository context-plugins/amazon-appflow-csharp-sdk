using AmazonAppflow.Models;

namespace AmazonAppflow.Requests.Connectors;

/// <summary>
/// The inputs of the ListConnectorEntities operation.
/// </summary>
public sealed record ListConnectorEntitiesOperationRequest
{
    public ListConnectorEntitiesRequest? Body { get; init; }
}
