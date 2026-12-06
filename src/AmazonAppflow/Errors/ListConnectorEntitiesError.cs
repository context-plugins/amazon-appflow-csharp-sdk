using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonAppflow.Core.ErrorResponse;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models;

namespace AmazonAppflow.Errors;

public sealed class ListConnectorEntitiesError : ApiError
{
    private readonly Optional<ConnectorAuthenticationException> _connectorAuthenticationExceptionValue;

    private readonly Optional<ConnectorServerException> _connectorServerExceptionValue;

    private readonly Optional<InternalServerException> _internalServerExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private ListConnectorEntitiesError(Optional<ConnectorAuthenticationException> connectorAuthenticationExceptionValue,
        Optional<ConnectorServerException> connectorServerExceptionValue,
        Optional<InternalServerException> internalServerExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _connectorAuthenticationExceptionValue = connectorAuthenticationExceptionValue;
        _connectorServerExceptionValue = connectorServerExceptionValue;
        _internalServerExceptionValue = internalServerExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
    }

    private static ListConnectorEntitiesError AsConnectorAuthenticationException(ConnectorAuthenticationException value) =>
        new(Optional<ConnectorAuthenticationException>.Some(value), default, default, default, default);

    private static ListConnectorEntitiesError AsConnectorServerException(ConnectorServerException value) =>
        new(default, Optional<ConnectorServerException>.Some(value), default, default, default);

    private static ListConnectorEntitiesError AsInternalServerException(InternalServerException value) =>
        new(default, default, Optional<InternalServerException>.Some(value), default, default);

    private static ListConnectorEntitiesError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(default, default, default, Optional<ResourceNotFoundException>.Some(value), default);

    private static ListConnectorEntitiesError AsFallback(RawError value) =>
        new(default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetConnectorAuthenticationException([NotNullWhen(true)] out ConnectorAuthenticationException? value) =>
        _connectorAuthenticationExceptionValue.TryGetValue(out value);

    public bool TryGetConnectorServerException([NotNullWhen(true)] out ConnectorServerException? value) =>
        _connectorServerExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value) =>
        _internalServerExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ConnectorAuthenticationException, TResult> onConnectorAuthenticationException,
        Func<ConnectorServerException, TResult> onConnectorServerException,
        Func<InternalServerException, TResult> onInternalServerException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetConnectorAuthenticationException(
                out var connectorAuthenticationExceptionValue) => onConnectorAuthenticationException(
                connectorAuthenticationExceptionValue),
            _ when TryGetConnectorServerException(out var connectorServerExceptionValue) => onConnectorServerException(
                connectorServerExceptionValue),
            _ when TryGetInternalServerException(out var internalServerExceptionValue) => onInternalServerException(
                internalServerExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(ListConnectorEntitiesError)} holds no value.")
        };

    public void Match(Action<ConnectorAuthenticationException> onConnectorAuthenticationException,
        Action<ConnectorServerException> onConnectorServerException,
        Action<InternalServerException> onInternalServerException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<RawError> otherwise)
    {
        if (TryGetConnectorAuthenticationException(
            out var connectorAuthenticationExceptionValue)) onConnectorAuthenticationException(
            connectorAuthenticationExceptionValue);
        else if (TryGetConnectorServerException(out var connectorServerExceptionValue)) onConnectorServerException(
            connectorServerExceptionValue);
        else if (TryGetInternalServerException(out var internalServerExceptionValue)) onInternalServerException(
            internalServerExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(ListConnectorEntitiesError)} holds no value.");
    }

    private static Task<ListConnectorEntitiesError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ConnectorServerException>().As(AsConnectorServerException),
            401 => response.Json<ConnectorAuthenticationException>().As(AsConnectorAuthenticationException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            500 => response.Json<InternalServerException>().As(AsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<ListConnectorEntitiesError> Response { get; } = new(Create);
}
