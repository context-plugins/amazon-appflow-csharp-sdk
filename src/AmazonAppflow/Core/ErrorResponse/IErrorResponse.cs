using System.Threading;
using System.Threading.Tasks;
using AmazonAppflow.Core.Models;

namespace AmazonAppflow.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
