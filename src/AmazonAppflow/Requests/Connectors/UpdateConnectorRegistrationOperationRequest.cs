using AmazonAppflow.Models;

namespace AmazonAppflow.Requests.Connectors;

/// <summary>
/// The inputs of the UpdateConnectorRegistration operation.
/// </summary>
public sealed record UpdateConnectorRegistrationOperationRequest
{
    public UpdateConnectorRegistrationRequest? Body { get; init; }
}
