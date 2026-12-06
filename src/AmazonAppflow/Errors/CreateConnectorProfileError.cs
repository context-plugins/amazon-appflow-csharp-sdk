using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonAppflow.Core.ErrorResponse;
using AmazonAppflow.Core.Models;
using AmazonAppflow.Models;

namespace AmazonAppflow.Errors;

public sealed class CreateConnectorProfileError : ApiError
{
    private readonly Optional<ConflictException> _conflictExceptionValue;

    private readonly Optional<ConnectorAuthenticationException> _connectorAuthenticationExceptionValue;

    private readonly Optional<InternalServerException> _internalServerExceptionValue;

    private readonly Optional<ServiceQuotaExceededException> _serviceQuotaExceededExceptionValue;

    private readonly Optional<ValidationExceptionModel> _validationExceptionModelValue;

    private CreateConnectorProfileError(Optional<ConflictException> conflictExceptionValue,
        Optional<ConnectorAuthenticationException> connectorAuthenticationExceptionValue,
        Optional<InternalServerException> internalServerExceptionValue,
        Optional<ServiceQuotaExceededException> serviceQuotaExceededExceptionValue,
        Optional<ValidationExceptionModel> validationExceptionModelValue,
        Optional<RawError> fallback) : base(fallback)
    {
        _conflictExceptionValue = conflictExceptionValue;
        _connectorAuthenticationExceptionValue = connectorAuthenticationExceptionValue;
        _internalServerExceptionValue = internalServerExceptionValue;
        _serviceQuotaExceededExceptionValue = serviceQuotaExceededExceptionValue;
        _validationExceptionModelValue = validationExceptionModelValue;
    }

    private static CreateConnectorProfileError AsConflictException(ConflictException value) =>
        new(Optional<ConflictException>.Some(value), default, default, default, default, default);

    private static CreateConnectorProfileError AsConnectorAuthenticationException(ConnectorAuthenticationException value) =>
        new(default, Optional<ConnectorAuthenticationException>.Some(value), default, default, default, default);

    private static CreateConnectorProfileError AsInternalServerException(InternalServerException value) =>
        new(default, default, Optional<InternalServerException>.Some(value), default, default, default);

    private static CreateConnectorProfileError AsServiceQuotaExceededException(ServiceQuotaExceededException value) =>
        new(default, default, default, Optional<ServiceQuotaExceededException>.Some(value), default, default);

    private static CreateConnectorProfileError AsValidationExceptionModel(ValidationExceptionModel value) =>
        new(default, default, default, default, Optional<ValidationExceptionModel>.Some(value), default);

    private static CreateConnectorProfileError AsFallback(RawError value) =>
        new(default, default, default, default, default, Optional<RawError>.Some(value));

    public bool TryGetConflictException([NotNullWhen(true)] out ConflictException? value) =>
        _conflictExceptionValue.TryGetValue(out value);

    public bool TryGetConnectorAuthenticationException([NotNullWhen(true)] out ConnectorAuthenticationException? value) =>
        _connectorAuthenticationExceptionValue.TryGetValue(out value);

    public bool TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value) =>
        _internalServerExceptionValue.TryGetValue(out value);

    public bool TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value) =>
        _serviceQuotaExceededExceptionValue.TryGetValue(out value);

    public bool TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value) =>
        _validationExceptionModelValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<ConflictException, TResult> onConflictException,
        Func<ConnectorAuthenticationException, TResult> onConnectorAuthenticationException,
        Func<InternalServerException, TResult> onInternalServerException,
        Func<ServiceQuotaExceededException, TResult> onServiceQuotaExceededException,
        Func<ValidationExceptionModel, TResult> onValidationExceptionModel,
        Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetConflictException(out var conflictExceptionValue) => onConflictException(
                conflictExceptionValue),
            _ when TryGetConnectorAuthenticationException(
                out var connectorAuthenticationExceptionValue) => onConnectorAuthenticationException(
                connectorAuthenticationExceptionValue),
            _ when TryGetInternalServerException(out var internalServerExceptionValue) => onInternalServerException(
                internalServerExceptionValue),
            _ when TryGetServiceQuotaExceededException(
                out var serviceQuotaExceededExceptionValue) => onServiceQuotaExceededException(
                serviceQuotaExceededExceptionValue),
            _ when TryGetValidationExceptionModel(out var validationExceptionModelValue) => onValidationExceptionModel(
                validationExceptionModelValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(CreateConnectorProfileError)} holds no value.")
        };

    public void Match(Action<ConflictException> onConflictException,
        Action<ConnectorAuthenticationException> onConnectorAuthenticationException,
        Action<InternalServerException> onInternalServerException,
        Action<ServiceQuotaExceededException> onServiceQuotaExceededException,
        Action<ValidationExceptionModel> onValidationExceptionModel,
        Action<RawError> otherwise)
    {
        if (TryGetConflictException(out var conflictExceptionValue)) onConflictException(conflictExceptionValue);
        else if (TryGetConnectorAuthenticationException(
            out var connectorAuthenticationExceptionValue)) onConnectorAuthenticationException(
            connectorAuthenticationExceptionValue);
        else if (TryGetInternalServerException(out var internalServerExceptionValue)) onInternalServerException(
            internalServerExceptionValue);
        else if (TryGetServiceQuotaExceededException(
            out var serviceQuotaExceededExceptionValue)) onServiceQuotaExceededException(
            serviceQuotaExceededExceptionValue);
        else if (TryGetValidationExceptionModel(out var validationExceptionModelValue)) onValidationExceptionModel(
            validationExceptionModelValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(CreateConnectorProfileError)} holds no value.");
    }

    private static Task<CreateConnectorProfileError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 => response.Json<ValidationExceptionModel>().As(AsValidationExceptionModel),
            401 => response.Json<ConnectorAuthenticationException>().As(AsConnectorAuthenticationException),
            402 => response.Json<ServiceQuotaExceededException>().As(AsServiceQuotaExceededException),
            409 => response.Json<ConflictException>().As(AsConflictException),
            500 => response.Json<InternalServerException>().As(AsInternalServerException),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<CreateConnectorProfileError> Response { get; } = new(Create);
}
