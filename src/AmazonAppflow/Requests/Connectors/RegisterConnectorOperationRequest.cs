using AmazonAppflow.Models;

namespace AmazonAppflow.Requests.Connectors;

/// <summary>
/// The inputs of the RegisterConnector operation.
/// </summary>
public sealed record RegisterConnectorOperationRequest
{
    public RegisterConnectorRequest? Body { get; init; }
}
