using AmazonAppflow.Models;

namespace AmazonAppflow.Requests.Connectors;

/// <summary>
/// The inputs of the UpdateConnectorProfile operation.
/// </summary>
public sealed record UpdateConnectorProfileOperationRequest
{
    public UpdateConnectorProfileRequest? Body { get; init; }
}
