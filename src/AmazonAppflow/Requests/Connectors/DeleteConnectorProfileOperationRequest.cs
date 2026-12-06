using AmazonAppflow.Models;

namespace AmazonAppflow.Requests.Connectors;

/// <summary>
/// The inputs of the DeleteConnectorProfile operation.
/// </summary>
public sealed record DeleteConnectorProfileOperationRequest
{
    public DeleteConnectorProfileRequest? Body { get; init; }
}
