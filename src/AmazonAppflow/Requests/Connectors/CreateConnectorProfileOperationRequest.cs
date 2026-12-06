using AmazonAppflow.Models;

namespace AmazonAppflow.Requests.Connectors;

/// <summary>
/// The inputs of the CreateConnectorProfile operation.
/// </summary>
public sealed record CreateConnectorProfileOperationRequest
{
    public CreateConnectorProfileRequest? Body { get; init; }
}
