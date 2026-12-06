using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonAppflow.Core.ErrorResponse;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models;

namespace AmazonAppflow.Errors;

public sealed class UpdateConnectorRegistrationError : ApiError
{
    private readonly Optional<AccessDeniedException> _accessDeniedExceptionValue;

    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<ConnectorAuthenticationException> _connectorAuthenticationExceptionValue;

    private readonly Optional<ConnectorServerException> _connectorServerExceptionValue;

    private readonly Optional<InternalServerException> _internalServerExceptionValue;

    private readonly Optional<ResourceNotFoundException> _resourceNotFoundExceptionValue;

    private readonly Optional<ServiceQuotaExceededException> _serviceQuotaExceededExceptionValue;

    private readonly Optional<ThrottlingException> _throttlingExceptionValue;

    private UpdateConnectorRegistrationError(Optional<AccessDeniedException> accessDeniedExceptionValue,
        Optional<ConflictException> conflictExceptionValue,
        Optional<ConnectorAuthenticationException> connectorAuthenticationExceptionValue,
        Optional<ConnectorServerException> connectorServerExceptionValue,
        Optional<InternalServerException> internalServerExceptionValue,
        Optional<ResourceNotFoundException> resourceNotFoundExceptionValue,
        Optional<ServiceQuotaExceededException> serviceQuotaExceededExceptionValue,
        Optional<ThrottlingException> throttlingExceptionValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _accessDeniedExceptionValue = accessDeniedExceptionValue;
        _conflictExceptionValue = conflictExceptionValue;
        _connectorAuthenticationExceptionValue = connectorAuthenticationExceptionValue;
        _connectorServerExceptionValue = connectorServerExceptionValue;
        _internalServerExceptionValue = internalServerExceptionValue;
        _resourceNotFoundExceptionValue = resourceNotFoundExceptionValue;
        _serviceQuotaExceededExceptionValue = serviceQuotaExceededExceptionValue;
        _throttlingExceptionValue = throttlingExceptionValue;
    }

    private static UpdateConnectorRegistrationError AsAccessDeniedException(AccessDeniedException value) =>
        new(
            Optional<AccessDeniedException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static UpdateConnectorRegistrationError AsConflictException(ConflictException value) =>
        new(
            default,
            Optional<ConflictException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default,
            default);

    private static UpdateConnectorRegistrationError AsConnectorAuthenticationException(ConnectorAuthenticationException value) =>
        new(
            default,
            default,
            Optional<ConnectorAuthenticationException>.Some(value),
            default,
            default,
            default,
            default,
            default,
            default);

    private static UpdateConnectorRegistrationError AsConnectorServerException(ConnectorServerException value) =>
        new(
            default,
            default,
            default,
            Optional<ConnectorServerException>.Some(value),
            default,
            default,
            default,
            default,
            default);

    private static UpdateConnectorRegistrationError AsInternalServerException(InternalServerException value) =>
        new(
            default,
            default,
            default,
            default,
            Optional<InternalServerException>.Some(value),
            default,
            default,
            default,
            default);

    private static UpdateConnectorRegistrationError AsResourceNotFoundException(ResourceNotFoundException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            Optional<ResourceNotFoundException>.Some(value),
            default,
            default,
            default);

    private static UpdateConnectorRegistrationError AsServiceQuotaExceededException(ServiceQuotaExceededException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<ServiceQuotaExceededException>.Some(value),
            default,
            default);

    private static UpdateConnectorRegistrationError AsThrottlingException(ThrottlingException value) =>
        new(
            default,
            default,
            default,
            default,
            default,
            default,
            default,
            Optional<ThrottlingException>.Some(value),
            default);

    private static UpdateConnectorRegistrationError AsFallback(RawError value) =>
        new(default, default, default, default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value) =>
        _accessDeniedExceptionValue.TryGetValue(out value);

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

    public bool TryGetConnectorAuthenticationException([NotNullWhen(true)] out ConnectorAuthenticationException? value) =>
        _connectorAuthenticationExceptionValue.TryGetValue(out value);

    public bool TryGetConnectorServerException([NotNullWhen(true)] out ConnectorServerException? value) =>
        _connectorServerExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value) =>
        _internalServerExceptionValue.TryGetValue(out value);

    public bool TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value) =>
        _resourceNotFoundExceptionValue.TryGetValue(out value);

    public bool TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value) =>
        _serviceQuotaExceededExceptionValue.TryGetValue(out value);

    public bool TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value) =>
        _throttlingExceptionValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<AccessDeniedException, TResult> onAccessDeniedException,
        Func<ConflictException, TResult> onConflictException,
        Func<ConnectorAuthenticationException, TResult> onConnectorAuthenticationException,
        Func<ConnectorServerException, TResult> onConnectorServerException,
        Func<InternalServerException, TResult> onInternalServerException,
        Func<ResourceNotFoundException, TResult> onResourceNotFoundException,
        Func<ServiceQuotaExceededException, TResult> onServiceQuotaExceededException,
        Func<ThrottlingException, TResult> onThrottlingException,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetAccessDeniedException(out var accessDeniedExceptionValue) => onAccessDeniedException(
                accessDeniedExceptionValue),
            _ when TryGetConflictException(out var conflictExceptionValue) => onConflictException(
                conflictExceptionValue),
            _ when TryGetConnectorAuthenticationException(
                out var connectorAuthenticationExceptionValue) => onConnectorAuthenticationException(
                connectorAuthenticationExceptionValue),
            _ when TryGetConnectorServerException(out var connectorServerExceptionValue) => onConnectorServerException(
                connectorServerExceptionValue),
            _ when TryGetInternalServerException(out var internalServerExceptionValue) => onInternalServerException(
                internalServerExceptionValue),
            _ when TryGetResourceNotFoundException(
                out var resourceNotFoundExceptionValue) => onResourceNotFoundException(resourceNotFoundExceptionValue),
            _ when TryGetServiceQuotaExceededException(
                out var serviceQuotaExceededExceptionValue) => onServiceQuotaExceededException(
                serviceQuotaExceededExceptionValue),
            _ when TryGetThrottlingException(out var throttlingExceptionValue) => onThrottlingException(
                throttlingExceptionValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateConnectorRegistrationError)} holds no value.")
        };

    public void Match(Action<AccessDeniedException> onAccessDeniedException,
        Action<ConflictException> onConflictException,
        Action<ConnectorAuthenticationException> onConnectorAuthenticationException,
        Action<ConnectorServerException> onConnectorServerException,
        Action<InternalServerException> onInternalServerException,
        Action<ResourceNotFoundException> onResourceNotFoundException,
        Action<ServiceQuotaExceededException> onServiceQuotaExceededException,
        Action<ThrottlingException> onThrottlingException,
        Action<RawError> otherwise)
    {
        if (TryGetAccessDeniedException(out var accessDeniedExceptionValue)) onAccessDeniedException(
            accessDeniedExceptionValue);
        else if (TryGetConflictException(out var conflictExceptionValue)) onConflictException(conflictExceptionValue);
        else if (TryGetConnectorAuthenticationException(
            out var connectorAuthenticationExceptionValue)) onConnectorAuthenticationException(
            connectorAuthenticationExceptionValue);
        else if (TryGetConnectorServerException(out var connectorServerExceptionValue)) onConnectorServerException(
            connectorServerExceptionValue);
        else if (TryGetInternalServerException(out var internalServerExceptionValue)) onInternalServerException(
            internalServerExceptionValue);
        else if (TryGetResourceNotFoundException(out var resourceNotFoundExceptionValue)) onResourceNotFoundException(
            resourceNotFoundExceptionValue);
        else if (TryGetServiceQuotaExceededException(
            out var serviceQuotaExceededExceptionValue)) onServiceQuotaExceededException(
            serviceQuotaExceededExceptionValue);
        else if (TryGetThrottlingException(out var throttlingExceptionValue)) onThrottlingException(
            throttlingExceptionValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateConnectorRegistrationError)} holds no value.");
    }

    private static Task<UpdateConnectorRegistrationError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ConnectorServerException>().As(AsConnectorServerException),
            401 => response.Json<ConnectorAuthenticationException>().As(AsConnectorAuthenticationException),
            402 => response.Json<ServiceQuotaExceededException>().As(AsServiceQuotaExceededException),
            403 => response.Json<AccessDeniedException>().As(AsAccessDeniedException),
            404 => response.Json<ResourceNotFoundException>().As(AsResourceNotFoundException),
            409 => response.Json<ConflictException>().As(AsConflictException),
            429 => response.Json<ThrottlingException>().As(AsThrottlingException),
            500 => response.Json<InternalServerException>().As(AsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateConnectorRegistrationError> Response { get; } = new(Create);
}
