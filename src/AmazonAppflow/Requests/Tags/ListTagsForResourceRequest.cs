namespace AmazonAppflow.Requests.Tags;

/// <summary>
/// The inputs of the ListTagsForResource operation.
/// </summary>
public sealed record ListTagsForResourceRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the specified flow.
    /// </summary>
    public required string ResourceArn { get; init; }
}
