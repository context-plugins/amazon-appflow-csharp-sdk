using AmazonAppflow.Core;
using AmazonAppflow.Core.Authentication;
using AmazonAppflow.Core.Authentication.ApiKey;

namespace AmazonAppflow;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonAppflowClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_APPFLOW_SIGV4"));
    }
}
