<!-- Generated file — do not edit; regenerated with the SDK. -->

# Flows — operations

Accessor: `client.Flows` · Source: `src/AmazonAppflow/Api/Flows.cs` · 9 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CancelFlowExecutions

- **Auth**: `options.Sigv4`
- **Signature**: `CancelFlowExecutions(CancelFlowExecutionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CancelFlowExecutionsResponse`
- **Result**: `Task<ApiResult<CancelFlowExecutionsResponse, CancelFlowExecutionsError>> CancelFlowExecutionsAsResult(CancelFlowExecutionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CancelFlowExecutionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetThrottlingException([NotNullWhen(true)] out ThrottlingException? value)` [429] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CancelFlowExecutionsOperationRequest` | `src/AmazonAppflow/Requests/Flows/CancelFlowExecutionsOperationRequest.cs` |
| `CancelFlowExecutionsRequest` | `src/AmazonAppflow/Models/CancelFlowExecutionsRequest.cs` |
| `CancelFlowExecutionsResponse` | `src/AmazonAppflow/Models/CancelFlowExecutionsResponse.cs` |
| `CancelFlowExecutionsError` | `src/AmazonAppflow/Errors/CancelFlowExecutionsError.cs` |
| `ValidationExceptionModel` | `src/AmazonAppflow/Models/ValidationExceptionModel.cs` |
| `AccessDeniedException` | `src/AmazonAppflow/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAppflow/Models/ResourceNotFoundException.cs` |
| `ThrottlingException` | `src/AmazonAppflow/Models/ThrottlingException.cs` |
| `InternalServerException` | `src/AmazonAppflow/Models/InternalServerException.cs` |

### CreateFlow

- **Auth**: `options.Sigv4`
- **Signature**: `CreateFlow(CreateFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CreateFlowResponse`
- **Result**: `Task<ApiResult<CreateFlowResponse, CreateFlowError>> CreateFlowAsResult(CreateFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<CreateFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectorServerException([NotNullWhen(true)] out ConnectorServerException? value)` [400] · `TryGetConnectorAuthenticationException([NotNullWhen(true)] out ConnectorAuthenticationException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateFlowOperationRequest` | `src/AmazonAppflow/Requests/Flows/CreateFlowOperationRequest.cs` |
| `CreateFlowRequest` | `src/AmazonAppflow/Models/CreateFlowRequest.cs` |
| `CreateFlowResponse` | `src/AmazonAppflow/Models/CreateFlowResponse.cs` |
| `CreateFlowError` | `src/AmazonAppflow/Errors/CreateFlowError.cs` |
| `ConnectorServerException` | `src/AmazonAppflow/Models/ConnectorServerException.cs` |
| `ConnectorAuthenticationException` | `src/AmazonAppflow/Models/ConnectorAuthenticationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonAppflow/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonAppflow/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAppflow/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonAppflow/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonAppflow/Models/InternalServerException.cs` |

### DeleteFlow

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteFlow(DeleteFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyDictionary<string, JsonElement>`
- **Result**: `Task<ApiResult<IReadOnlyDictionary<string, JsonElement>, DeleteFlowError>> DeleteFlowAsResult(DeleteFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DeleteFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteFlowOperationRequest` | `src/AmazonAppflow/Requests/Flows/DeleteFlowOperationRequest.cs` |
| `DeleteFlowRequest` | `src/AmazonAppflow/Models/DeleteFlowRequest.cs` |
| `DeleteFlowError` | `src/AmazonAppflow/Errors/DeleteFlowError.cs` |
| `ResourceNotFoundException` | `src/AmazonAppflow/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonAppflow/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonAppflow/Models/InternalServerException.cs` |

### DescribeFlow

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFlow(DescribeFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeFlowResponse`
- **Result**: `Task<ApiResult<DescribeFlowResponse, DescribeFlowError>> DescribeFlowAsResult(DescribeFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFlowOperationRequest` | `src/AmazonAppflow/Requests/Flows/DescribeFlowOperationRequest.cs` |
| `DescribeFlowRequest` | `src/AmazonAppflow/Models/DescribeFlowRequest.cs` |
| `DescribeFlowResponse` | `src/AmazonAppflow/Models/DescribeFlowResponse.cs` |
| `DescribeFlowError` | `src/AmazonAppflow/Errors/DescribeFlowError.cs` |
| `ResourceNotFoundException` | `src/AmazonAppflow/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAppflow/Models/InternalServerException.cs` |

### DescribeFlowExecutionRecords

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeFlowExecutionRecords(DescribeFlowExecutionRecordsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DescribeFlowExecutionRecordsResponse`
- **Result**: `Task<ApiResult<DescribeFlowExecutionRecordsResponse, DescribeFlowExecutionRecordsError>> DescribeFlowExecutionRecordsAsResult(DescribeFlowExecutionRecordsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<DescribeFlowExecutionRecordsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeFlowExecutionRecordsOperationRequest` | `src/AmazonAppflow/Requests/Flows/DescribeFlowExecutionRecordsOperationRequest.cs` |
| `DescribeFlowExecutionRecordsRequest` | `src/AmazonAppflow/Models/DescribeFlowExecutionRecordsRequest.cs` |
| `DescribeFlowExecutionRecordsResponse` | `src/AmazonAppflow/Models/DescribeFlowExecutionRecordsResponse.cs` |
| `DescribeFlowExecutionRecordsError` | `src/AmazonAppflow/Errors/DescribeFlowExecutionRecordsError.cs` |
| `ValidationExceptionModel` | `src/AmazonAppflow/Models/ValidationExceptionModel.cs` |
| `ResourceNotFoundException` | `src/AmazonAppflow/Models/ResourceNotFoundException.cs` |
| `InternalServerException` | `src/AmazonAppflow/Models/InternalServerException.cs` |

### ListFlows

- **Auth**: `options.Sigv4`
- **Signature**: `ListFlows(ListFlowsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ListFlowsResponse`
- **Result**: `Task<ApiResult<ListFlowsResponse, ListFlowsError>> ListFlowsAsResult(ListFlowsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<ListFlowsError>` — **Case A (typed)**
- **Error accessors**: `TryGetValidationExceptionModel([NotNullWhen(true)] out ValidationExceptionModel? value)` [400] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListFlowsOperationRequest` | `src/AmazonAppflow/Requests/Flows/ListFlowsOperationRequest.cs` |
| `ListFlowsRequest` | `src/AmazonAppflow/Models/ListFlowsRequest.cs` |
| `ListFlowsResponse` | `src/AmazonAppflow/Models/ListFlowsResponse.cs` |
| `ListFlowsError` | `src/AmazonAppflow/Errors/ListFlowsError.cs` |
| `ValidationExceptionModel` | `src/AmazonAppflow/Models/ValidationExceptionModel.cs` |
| `InternalServerException` | `src/AmazonAppflow/Models/InternalServerException.cs` |

### StartFlow

- **Auth**: `options.Sigv4`
- **Signature**: `StartFlow(StartFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StartFlowResponse`
- **Result**: `Task<ApiResult<StartFlowResponse, StartFlowError>> StartFlowAsResult(StartFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StartFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StartFlowOperationRequest` | `src/AmazonAppflow/Requests/Flows/StartFlowOperationRequest.cs` |
| `StartFlowRequest` | `src/AmazonAppflow/Models/StartFlowRequest.cs` |
| `StartFlowResponse` | `src/AmazonAppflow/Models/StartFlowResponse.cs` |
| `StartFlowError` | `src/AmazonAppflow/Errors/StartFlowError.cs` |
| `ServiceQuotaExceededException` | `src/AmazonAppflow/Models/ServiceQuotaExceededException.cs` |
| `ResourceNotFoundException` | `src/AmazonAppflow/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonAppflow/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonAppflow/Models/InternalServerException.cs` |

### StopFlow

- **Auth**: `options.Sigv4`
- **Signature**: `StopFlow(StopFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StopFlowResponse`
- **Result**: `Task<ApiResult<StopFlowResponse, StopFlowError>> StopFlowAsResult(StopFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<StopFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetUnsupportedOperationException([NotNullWhen(true)] out UnsupportedOperationException? value)` [400] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `StopFlowOperationRequest` | `src/AmazonAppflow/Requests/Flows/StopFlowOperationRequest.cs` |
| `StopFlowRequest` | `src/AmazonAppflow/Models/StopFlowRequest.cs` |
| `StopFlowResponse` | `src/AmazonAppflow/Models/StopFlowResponse.cs` |
| `StopFlowError` | `src/AmazonAppflow/Errors/StopFlowError.cs` |
| `UnsupportedOperationException` | `src/AmazonAppflow/Models/UnsupportedOperationException.cs` |
| `ResourceNotFoundException` | `src/AmazonAppflow/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonAppflow/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonAppflow/Models/InternalServerException.cs` |

### UpdateFlow

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateFlow(UpdateFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UpdateFlowResponse`
- **Result**: `Task<ApiResult<UpdateFlowResponse, UpdateFlowError>> UpdateFlowAsResult(UpdateFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Error**: `ApiException<UpdateFlowError>` — **Case A (typed)**
- **Error accessors**: `TryGetConnectorServerException([NotNullWhen(true)] out ConnectorServerException? value)` [400] · `TryGetConnectorAuthenticationException([NotNullWhen(true)] out ConnectorAuthenticationException? value)` [401] · `TryGetServiceQuotaExceededException([NotNullWhen(true)] out ServiceQuotaExceededException? value)` [402] · `TryGetAccessDeniedException([NotNullWhen(true)] out AccessDeniedException? value)` [403] · `TryGetResourceNotFoundException([NotNullWhen(true)] out ResourceNotFoundException? value)` [404] · `TryGetConflictException([NotNullWhen(true)] out ConflictException? value)` [409] · `TryGetInternalServerException([NotNullWhen(true)] out InternalServerException? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateFlowOperationRequest` | `src/AmazonAppflow/Requests/Flows/UpdateFlowOperationRequest.cs` |
| `UpdateFlowRequest` | `src/AmazonAppflow/Models/UpdateFlowRequest.cs` |
| `UpdateFlowResponse` | `src/AmazonAppflow/Models/UpdateFlowResponse.cs` |
| `UpdateFlowError` | `src/AmazonAppflow/Errors/UpdateFlowError.cs` |
| `ConnectorServerException` | `src/AmazonAppflow/Models/ConnectorServerException.cs` |
| `ConnectorAuthenticationException` | `src/AmazonAppflow/Models/ConnectorAuthenticationException.cs` |
| `ServiceQuotaExceededException` | `src/AmazonAppflow/Models/ServiceQuotaExceededException.cs` |
| `AccessDeniedException` | `src/AmazonAppflow/Models/AccessDeniedException.cs` |
| `ResourceNotFoundException` | `src/AmazonAppflow/Models/ResourceNotFoundException.cs` |
| `ConflictException` | `src/AmazonAppflow/Models/ConflictException.cs` |
| `InternalServerException` | `src/AmazonAppflow/Models/InternalServerException.cs` |

