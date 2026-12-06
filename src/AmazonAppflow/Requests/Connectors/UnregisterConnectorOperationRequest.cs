using AmazonAppflow.Models;

namespace AmazonAppflow.Requests.Connectors;

/// <summary>
/// The inputs of the UnregisterConnector operation.
/// </summary>
public sealed record UnregisterConnectorOperationRequest
{
    public UnregisterConnectorRequest? Body { get; init; }
}
