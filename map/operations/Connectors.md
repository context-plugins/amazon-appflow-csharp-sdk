<!-- Generated file — do not edit; regenerated with the SDK. -->

# Connectors — operations

Accessor: `client.Connectors` · Source: `src/AmazonAppflow/Api/Connectors.cs` · 13 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateConnectorProfile

- **Auth**: `options.Sigv4`
- **Signature**: `CreateConnectorProfile(CreateConnectorProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateConnectorProfileResponse`
- **Result**: `Task<ApiResult<CreateConnectorProfileResponse, CreateConnectorProfileError>> CreateConnectorProfileAsResult(CreateConnectorProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateConnectorProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetConnectorAuthenticationException([NotNullWhen(true)] out ConnectorAuthenticationException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateConnectorProfileOperationRequest` | `src/AmazonAppflow/Requests/Connectors/CreateConnectorProfileOperationRequest.cs` |
| `CreateConnectorProfileRequest` | `src/AmazonAppflow/Models/CreateConnectorProfileRequest.cs` |
| `CreateConnectorProfileResponse` | `src/AmazonAppflow/Models/CreateConnectorProfileResponse.cs` |
| `CreateConnectorProfileError` | `src/AmazonAppflow/Errors/CreateConnectorProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonAppflow/Models/ValidationExceptionModel.cs` |
| `ConnectorAuthenticationException` | `src/AmazonAppflow/Models/ConnectorAuthenticationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonAppflow/Models/ServiceQuotaExceededException.cs` |
| `ConflictException` | `src/AmazonAppflow/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonAppflow/Models/InternalServerException.cs` |

### DeleteConnectorProfile

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteConnectorProfile(DeleteConnectorProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteConnectorProfileError>> DeleteConnectorProfileAsResult(DeleteConnectorProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteConnectorProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteConnectorProfileOperationRequest` | `src/AmazonAppflow/Requests/Connectors/DeleteConnectorProfileOperationRequest.cs` |
| `DeleteConnectorProfileRequest` | `src/AmazonAppflow/Models/DeleteConnectorProfileRequest.cs` |
| `DeleteConnectorProfileError` | `src/AmazonAppflow/Errors/DeleteConnectorProfileError.cs` |
| `ResourceNotFoundException` | `src/AmazonAppflow/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonAppflow/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonAppflow/Models/InternalServerException.cs` |

### DescribeConnector

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeConnector(DescribeConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeConnectorResponse`
- **Result**: `Task<ApiResult<DescribeConnectorResponse, DescribeConnectorError>> DescribeConnectorAsResult(DescribeConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeConnectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeConnectorOperationRequest` | `src/AmazonAppflow/Requests/Connectors/DescribeConnectorOperationRequest.cs` |
| `DescribeConnectorRequest` | `src/AmazonAppflow/Models/DescribeConnectorRequest.cs` |
| `DescribeConnectorResponse` | `src/AmazonAppflow/Models/DescribeConnectorResponse.cs` |
| `DescribeConnectorError` | `src/AmazonAppflow/Errors/DescribeConnectorError.cs` |
| `ValidationExceptionModel` | `src/AmazonAppflow/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonAppflow/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAppflow/Models/InternalServerException.cs` |

### DescribeConnectorEntity

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeConnectorEntity(DescribeConnectorEntityOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeConnectorEntityResponse`
- **Result**: `Task<ApiResult<DescribeConnectorEntityResponse, DescribeConnectorEntityError>> DescribeConnectorEntityAsResult(DescribeConnectorEntityOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeConnectorEntityError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectorServerException([NotNullWhen(true)] out ConnectorServerException? value)` [400] · `TryGetConnectorAuthenticationException([NotNullWhen(true)] out ConnectorAuthenticationException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeConnectorEntityOperationRequest` | `src/AmazonAppflow/Requests/Connectors/DescribeConnectorEntityOperationRequest.cs` |
| `DescribeConnectorEntityRequest` | `src/AmazonAppflow/Models/DescribeConnectorEntityRequest.cs` |
| `DescribeConnectorEntityResponse` | `src/AmazonAppflow/Models/DescribeConnectorEntityResponse.cs` |
| `DescribeConnectorEntityError` | `src/AmazonAppflow/Errors/DescribeConnectorEntityError.cs` |
| `ConnectorServerException` | `src/AmazonAppflow/Models/ConnectorServerException.cs` |
| `ConnectorAuthenticationException` | `src/AmazonAppflow/Models/ConnectorAuthenticationException.cs` |
| `ResourceNotFoundException` | `src/AmazonAppflow/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAppflow/Models/InternalServerException.cs` |

### DescribeConnectorProfiles

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeConnectorProfiles(DescribeConnectorProfilesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeConnectorProfilesResponse`
- **Result**: `Task<ApiResult<DescribeConnectorProfilesResponse, DescribeConnectorProfilesError>> DescribeConnectorProfilesAsResult(DescribeConnectorProfilesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeConnectorProfilesError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeConnectorProfilesOperationRequest` | `src/AmazonAppflow/Requests/Connectors/DescribeConnectorProfilesOperationRequest.cs` |
| `DescribeConnectorProfilesRequest` | `src/AmazonAppflow/Models/DescribeConnectorProfilesRequest.cs` |
| `DescribeConnectorProfilesResponse` | `src/AmazonAppflow/Models/DescribeConnectorProfilesResponse.cs` |
| `DescribeConnectorProfilesError` | `src/AmazonAppflow/Errors/DescribeConnectorProfilesError.cs` |
| `ValidationExceptionModel` | `src/AmazonAppflow/Models/ValidationExceptionModel.cs` |
| `InternalServerException` | `src/AmazonAppflow/Models/InternalServerException.cs` |

### DescribeConnectors

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeConnectors(DescribeConnectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeConnectorsResponse`
- **Result**: `Task<ApiResult<DescribeConnectorsResponse, DescribeConnectorsError>> DescribeConnectorsAsResult(DescribeConnectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeConnectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeConnectorsOperationRequest` | `src/AmazonAppflow/Requests/Connectors/DescribeConnectorsOperationRequest.cs` |
| `DescribeConnectorsRequest` | `src/AmazonAppflow/Models/DescribeConnectorsRequest.cs` |
| `DescribeConnectorsResponse` | `src/AmazonAppflow/Models/DescribeConnectorsResponse.cs` |
| `DescribeConnectorsError` | `src/AmazonAppflow/Errors/DescribeConnectorsError.cs` |
| `ValidationExceptionModel` | `src/AmazonAppflow/Models/ValidationExceptionModel.cs` |
| `InternalServerException` | `src/AmazonAppflow/Models/InternalServerException.cs` |

### ListConnectorEntities

- **Auth**: `options.Sigv4`
- **Signature**: `ListConnectorEntities(ListConnectorEntitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListConnectorEntitiesResponse`
- **Result**: `Task<ApiResult<ListConnectorEntitiesResponse, ListConnectorEntitiesError>> ListConnectorEntitiesAsResult(ListConnectorEntitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListConnectorEntitiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectorServerException([NotNullWhen(true)] out ConnectorServerException? value)` [400] · `TryGetConnectorAuthenticationException([NotNullWhen(true)] out ConnectorAuthenticationException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConnectorEntitiesOperationRequest` | `src/AmazonAppflow/Requests/Connectors/ListConnectorEntitiesOperationRequest.cs` |
| `ListConnectorEntitiesRequest` | `src/AmazonAppflow/Models/ListConnectorEntitiesRequest.cs` |
| `ListConnectorEntitiesResponse` | `src/AmazonAppflow/Models/ListConnectorEntitiesResponse.cs` |
| `ListConnectorEntitiesError` | `src/AmazonAppflow/Errors/ListConnectorEntitiesError.cs` |
| `ConnectorServerException` | `src/AmazonAppflow/Models/ConnectorServerException.cs` |
| `ConnectorAuthenticationException` | `src/AmazonAppflow/Models/ConnectorAuthenticationException.cs` |
| `ResourceNotFoundException` | `src/AmazonAppflow/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAppflow/Models/InternalServerException.cs` |

### ListConnectors

- **Auth**: `options.Sigv4`
- **Signature**: `ListConnectors(ListConnectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListConnectorsResponse`
- **Result**: `Task<ApiResult<ListConnectorsResponse, ListConnectorsError>> ListConnectorsAsResult(ListConnectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListConnectorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListConnectorsOperationRequest` | `src/AmazonAppflow/Requests/Connectors/ListConnectorsOperationRequest.cs` |
| `ListConnectorsRequest` | `src/AmazonAppflow/Models/ListConnectorsRequest.cs` |
| `ListConnectorsResponse` | `src/AmazonAppflow/Models/ListConnectorsResponse.cs` |
| `ListConnectorsError` | `src/AmazonAppflow/Errors/ListConnectorsError.cs` |
| `ValidationExceptionModel` | `src/AmazonAppflow/Models/ValidationExceptionModel.cs` |
| `InternalServerException` | `src/AmazonAppflow/Models/InternalServerException.cs` |

### RegisterConnector

- **Auth**: `options.Sigv4`
- **Signature**: `RegisterConnector(RegisterConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RegisterConnectorResponse`
- **Result**: `Task<ApiResult<RegisterConnectorResponse, RegisterConnectorError>> RegisterConnectorAsResult(RegisterConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<RegisterConnectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectorServerException([NotNullWhen(true)] out ConnectorServerException? value)` [400] · `TryGetConnectorAuthenticationException([NotNullWhen(true)] out ConnectorAuthenticationException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RegisterConnectorOperationRequest` | `src/AmazonAppflow/Requests/Connectors/RegisterConnectorOperationRequest.cs` |
| `RegisterConnectorRequest` | `src/AmazonAppflow/Models/RegisterConnectorRequest.cs` |
| `RegisterConnectorResponse` | `src/AmazonAppflow/Models/RegisterConnectorResponse.cs` |
| `RegisterConnectorError` | `src/AmazonAppflow/Errors/RegisterConnectorError.cs` |
| `ConnectorServerException` | `src/AmazonAppflow/Models/ConnectorServerException.cs` |
| `ConnectorAuthenticationException` | `src/AmazonAppflow/Models/ConnectorAuthenticationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonAppflow/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonAppflow/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAppflow/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonAppflow/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonAppflow/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAppflow/Models/InternalServerException.cs` |

### ResetConnectorMetadataCache

- **Auth**: `options.Sigv4`
- **Signature**: `ResetConnectorMetadataCache(ResetConnectorMetadataCacheOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, ResetConnectorMetadataCacheError>> ResetConnectorMetadataCacheAsResult(ResetConnectorMetadataCacheOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ResetConnectorMetadataCacheError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ResetConnectorMetadataCacheOperationRequest` | `src/AmazonAppflow/Requests/Connectors/ResetConnectorMetadataCacheOperationRequest.cs` |
| `ResetConnectorMetadataCacheRequest` | `src/AmazonAppflow/Models/ResetConnectorMetadataCacheRequest.cs` |
| `ResetConnectorMetadataCacheError` | `src/AmazonAppflow/Errors/ResetConnectorMetadataCacheError.cs` |
| `ValidationExceptionModel` | `src/AmazonAppflow/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonAppflow/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonAppflow/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonAppflow/Models/InternalServerException.cs` |

### UnregisterConnector

- **Auth**: `options.Sigv4`
- **Signature**: `UnregisterConnector(UnregisterConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, UnregisterConnectorError>> UnregisterConnectorAsResult(UnregisterConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UnregisterConnectorError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UnregisterConnectorOperationRequest` | `src/AmazonAppflow/Requests/Connectors/UnregisterConnectorOperationRequest.cs` |
| `UnregisterConnectorRequest` | `src/AmazonAppflow/Models/UnregisterConnectorRequest.cs` |
| `UnregisterConnectorError` | `src/AmazonAppflow/Errors/UnregisterConnectorError.cs` |
| `ResourceNotFoundException` | `src/AmazonAppflow/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonAppflow/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonAppflow/Models/InternalServerException.cs` |

### UpdateConnectorProfile

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConnectorProfile(UpdateConnectorProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateConnectorProfileResponse`
- **Result**: `Task<ApiResult<UpdateConnectorProfileResponse, UpdateConnectorProfileError>> UpdateConnectorProfileAsResult(UpdateConnectorProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateConnectorProfileError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetConnectorAuthenticationException([NotNullWhen(true)] out ConnectorAuthenticationException? value)` [401] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConnectorProfileOperationRequest` | `src/AmazonAppflow/Requests/Connectors/UpdateConnectorProfileOperationRequest.cs` |
| `UpdateConnectorProfileRequest` | `src/AmazonAppflow/Models/UpdateConnectorProfileRequest.cs` |
| `UpdateConnectorProfileResponse` | `src/AmazonAppflow/Models/UpdateConnectorProfileResponse.cs` |
| `UpdateConnectorProfileError` | `src/AmazonAppflow/Errors/UpdateConnectorProfileError.cs` |
| `ValidationExceptionModel` | `src/AmazonAppflow/Models/ValidationExceptionModel.cs` |
| `ConnectorAuthenticationException` | `src/AmazonAppflow/Models/ConnectorAuthenticationException.cs` |
| `ResourceNotFoundException` | `src/AmazonAppflow/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonAppflow/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonAppflow/Models/InternalServerException.cs` |

### UpdateConnectorRegistration

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateConnectorRegistration(UpdateConnectorRegistrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateConnectorRegistrationResponse`
- **Result**: `Task<ApiResult<UpdateConnectorRegistrationResponse, UpdateConnectorRegistrationError>> UpdateConnectorRegistrationAsResult(UpdateConnectorRegistrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateConnectorRegistrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectorServerException([NotNullWhen(true)] out ConnectorServerException? value)` [400] · `TryGetConnectorAuthenticationException([NotNullWhen(true)] out ConnectorAuthenticationException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateConnectorRegistrationOperationRequest` | `src/AmazonAppflow/Requests/Connectors/UpdateConnectorRegistrationOperationRequest.cs` |
| `UpdateConnectorRegistrationRequest` | `src/AmazonAppflow/Models/UpdateConnectorRegistrationRequest.cs` |
| `UpdateConnectorRegistrationResponse` | `src/AmazonAppflow/Models/UpdateConnectorRegistrationResponse.cs` |
| `UpdateConnectorRegistrationError` | `src/AmazonAppflow/Errors/UpdateConnectorRegistrationError.cs` |
| `ConnectorServerException` | `src/AmazonAppflow/Models/ConnectorServerException.cs` |
| `ConnectorAuthenticationException` | `src/AmazonAppflow/Models/ConnectorAuthenticationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonAppflow/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonAppflow/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAppflow/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonAppflow/Models/ConflictException.cs` |
| `ThrottlingException` | `src/AmazonAppflow/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAppflow/Models/InternalServerException.cs` |

