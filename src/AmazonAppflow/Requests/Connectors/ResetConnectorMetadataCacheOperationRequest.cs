using AmazonAppflow.Models;

namespace AmazonAppflow.Requests.Connectors;

/// <summary>
/// The inputs of the ResetConnectorMetadataCache operation.
/// </summary>
public sealed record ResetConnectorMetadataCacheOperationRequest
{
    public ResetConnectorMetadataCacheRequest? Body { get; init; }
}
