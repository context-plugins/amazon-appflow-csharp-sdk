using System.Collections.Generic;

namespace AmazonAppflow.Requests.Tags;

/// <summary>
/// The inputs of the UntagResource operation.
/// </summary>
public sealed record UntagResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the flow that you want to untag.
    /// </summary>
    public required string ResourceArn { get; init; }

    /// <summary>
    /// The tag keys associated with the tag that you want to remove from your flow.
    /// </summary>
    public required IReadOnlyList<string> TagKeys { get; init; }
}
