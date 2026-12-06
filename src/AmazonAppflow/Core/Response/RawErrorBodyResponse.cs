using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonAppflow.Core.ErrorResponse;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Core.Response;

internal sealed class RawErrorBodyResponse : IResponse<RawError>
{
    public static RawErrorBodyResponse Instance { get; } = new();

    private RawErrorBodyResponse() { }

    public HttpCompletionOption Completion => HttpCompletionOption.ResponseContentRead;

    public ValueTask<RawError> Map(ResponseContext context, CancellationToken cancellationToken) =>
        new(RawError.Create(context.Response, cancellationToken));
}
