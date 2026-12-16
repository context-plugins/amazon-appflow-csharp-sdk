# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and every operation's `…AsResult` sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonAppflowClient](src/AmazonAppflow/AmazonAppflowClient.cs)

## Connectors

> Source: [Connectors](src/AmazonAppflow/Api/Connectors.cs)

<details>
<summary><code>Task&lt;CreateConnectorProfileResponse&gt; CreateConnectorProfile(CreateConnectorProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Creates a new connector profile associated with your Amazon Web Services account. There is a soft quota of 100 connector profiles per Amazon Web Services account. If you need more connector profiles than this quota allows, you can submit a request to the Amazon AppFlow team through the Amazon AppFlow support channel. In each connector profile that you create, you can provide the credentials and properties for only one connector.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connectors.CreateConnectorProfile(new CreateConnectorProfileOperationRequest());
    // TODO: Handle 'response' of type CreateConnectorProfileResponse
}
catch (ApiException<CreateConnectorProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Connectors.CreateConnectorProfileAsResult(new CreateConnectorProfileOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateConnectorProfileResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateConnectorProfileOperationRequest](src/AmazonAppflow/Requests/Connectors/CreateConnectorProfileOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateConnectorProfileResponse](src/AmazonAppflow/Models/CreateConnectorProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[CreateConnectorProfileError](src/AmazonAppflow/Errors/CreateConnectorProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateConnectorProfileResponse, CreateConnectorProfileError&gt;&gt; CreateConnectorProfileAsResult(CreateConnectorProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteConnectorProfile(DeleteConnectorProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables you to delete an existing connector profile.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connectors.DeleteConnectorProfile(new DeleteConnectorProfileOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteConnectorProfileError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Connectors.DeleteConnectorProfileAsResult(new DeleteConnectorProfileOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteConnectorProfileOperationRequest](src/AmazonAppflow/Requests/Connectors/DeleteConnectorProfileOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[DeleteConnectorProfileError](src/AmazonAppflow/Errors/DeleteConnectorProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteConnectorProfileError&gt;&gt; DeleteConnectorProfileAsResult(DeleteConnectorProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeConnectorResponse&gt; DescribeConnector(DescribeConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the given custom connector registered in your Amazon Web Services account. This API can be used for custom connectors that are registered in your account and also for Amazon authored connectors.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connectors.DescribeConnector(new DescribeConnectorOperationRequest());
    // TODO: Handle 'response' of type DescribeConnectorResponse
}
catch (ApiException<DescribeConnectorError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Connectors.DescribeConnectorAsResult(new DescribeConnectorOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeConnectorResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeConnectorOperationRequest](src/AmazonAppflow/Requests/Connectors/DescribeConnectorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeConnectorResponse](src/AmazonAppflow/Models/DescribeConnectorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[DescribeConnectorError](src/AmazonAppflow/Errors/DescribeConnectorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeConnectorResponse, DescribeConnectorError&gt;&gt; DescribeConnectorAsResult(DescribeConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeConnectorEntityResponse&gt; DescribeConnectorEntity(DescribeConnectorEntityOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides details regarding the entity used with the connector, with a description of the data model for each field in that entity.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connectors.DescribeConnectorEntity(new DescribeConnectorEntityOperationRequest());
    // TODO: Handle 'response' of type DescribeConnectorEntityResponse
}
catch (ApiException<DescribeConnectorEntityError> ex)
{
    if (ex.Error.TryGetConnectorServerException(out var error))
    {
        // TODO: Handle 'error' of type ConnectorServerException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Connectors.DescribeConnectorEntityAsResult(new DescribeConnectorEntityOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeConnectorEntityResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConnectorServerException(out var payload))
    {
        // TODO: Handle 'payload' of type ConnectorServerException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeConnectorEntityOperationRequest](src/AmazonAppflow/Requests/Connectors/DescribeConnectorEntityOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeConnectorEntityResponse](src/AmazonAppflow/Models/DescribeConnectorEntityResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[DescribeConnectorEntityError](src/AmazonAppflow/Errors/DescribeConnectorEntityError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeConnectorEntityResponse, DescribeConnectorEntityError&gt;&gt; DescribeConnectorEntityAsResult(DescribeConnectorEntityOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeConnectorProfilesResponse&gt; DescribeConnectorProfiles(DescribeConnectorProfilesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns a list of connector-profile details matching the provided connector-profile names and connector-types. Both input lists are optional, and you can use them to filter the result. If no names or connector-types are provided, returns all connector profiles in a paginated form. If there is no match, this operation returns an empty list.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connectors.DescribeConnectorProfiles(new DescribeConnectorProfilesOperationRequest());
    // TODO: Handle 'response' of type DescribeConnectorProfilesResponse
}
catch (ApiException<DescribeConnectorProfilesError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Connectors.DescribeConnectorProfilesAsResult(new DescribeConnectorProfilesOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeConnectorProfilesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeConnectorProfilesOperationRequest](src/AmazonAppflow/Requests/Connectors/DescribeConnectorProfilesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeConnectorProfilesResponse](src/AmazonAppflow/Models/DescribeConnectorProfilesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[DescribeConnectorProfilesError](src/AmazonAppflow/Errors/DescribeConnectorProfilesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeConnectorProfilesResponse, DescribeConnectorProfilesError&gt;&gt; DescribeConnectorProfilesAsResult(DescribeConnectorProfilesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeConnectorsResponse&gt; DescribeConnectors(DescribeConnectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describes the connectors vended by Amazon AppFlow for specified connector types. If you don't specify a connector type, this operation describes all connectors vended by Amazon AppFlow. If there are more connectors than can be returned in one page, the response contains a nextToken object, which can be be passed in to the next call to the DescribeConnectors API operation to retrieve the next page.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connectors.DescribeConnectors(new DescribeConnectorsOperationRequest());
    // TODO: Handle 'response' of type DescribeConnectorsResponse
}
catch (ApiException<DescribeConnectorsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Connectors.DescribeConnectorsAsResult(new DescribeConnectorsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeConnectorsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeConnectorsOperationRequest](src/AmazonAppflow/Requests/Connectors/DescribeConnectorsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeConnectorsResponse](src/AmazonAppflow/Models/DescribeConnectorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[DescribeConnectorsError](src/AmazonAppflow/Errors/DescribeConnectorsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeConnectorsResponse, DescribeConnectorsError&gt;&gt; DescribeConnectorsAsResult(DescribeConnectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListConnectorEntitiesResponse&gt; ListConnectorEntities(ListConnectorEntitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the list of available connector entities supported by Amazon AppFlow. For example, you can query Salesforce for Account and Opportunity entities, or query ServiceNow for the Incident entity.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connectors.ListConnectorEntities(new ListConnectorEntitiesOperationRequest());
    // TODO: Handle 'response' of type ListConnectorEntitiesResponse
}
catch (ApiException<ListConnectorEntitiesError> ex)
{
    if (ex.Error.TryGetConnectorServerException(out var error))
    {
        // TODO: Handle 'error' of type ConnectorServerException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Connectors.ListConnectorEntitiesAsResult(new ListConnectorEntitiesOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListConnectorEntitiesResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConnectorServerException(out var payload))
    {
        // TODO: Handle 'payload' of type ConnectorServerException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConnectorEntitiesOperationRequest](src/AmazonAppflow/Requests/Connectors/ListConnectorEntitiesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListConnectorEntitiesResponse](src/AmazonAppflow/Models/ListConnectorEntitiesResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[ListConnectorEntitiesError](src/AmazonAppflow/Errors/ListConnectorEntitiesError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListConnectorEntitiesResponse, ListConnectorEntitiesError&gt;&gt; ListConnectorEntitiesAsResult(ListConnectorEntitiesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListConnectorsResponse&gt; ListConnectors(ListConnectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns the list of all registered custom connectors in your Amazon Web Services account. This API lists only custom connectors registered in this account, not the Amazon Web Services authored connectors.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connectors.ListConnectors(new ListConnectorsOperationRequest());
    // TODO: Handle 'response' of type ListConnectorsResponse
}
catch (ApiException<ListConnectorsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Connectors.ListConnectorsAsResult(new ListConnectorsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListConnectorsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListConnectorsOperationRequest](src/AmazonAppflow/Requests/Connectors/ListConnectorsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListConnectorsResponse](src/AmazonAppflow/Models/ListConnectorsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[ListConnectorsError](src/AmazonAppflow/Errors/ListConnectorsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListConnectorsResponse, ListConnectorsError&gt;&gt; ListConnectorsAsResult(ListConnectorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;RegisterConnectorResponse&gt; RegisterConnector(RegisterConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Registers a new custom connector with your Amazon Web Services account. Before you can register the connector, you must deploy the associated AWS lambda function in your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connectors.RegisterConnector(new RegisterConnectorOperationRequest());
    // TODO: Handle 'response' of type RegisterConnectorResponse
}
catch (ApiException<RegisterConnectorError> ex)
{
    if (ex.Error.TryGetConnectorServerException(out var error))
    {
        // TODO: Handle 'error' of type ConnectorServerException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Connectors.RegisterConnectorAsResult(new RegisterConnectorOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type RegisterConnectorResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConnectorServerException(out var payload))
    {
        // TODO: Handle 'payload' of type ConnectorServerException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RegisterConnectorOperationRequest](src/AmazonAppflow/Requests/Connectors/RegisterConnectorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[RegisterConnectorResponse](src/AmazonAppflow/Models/RegisterConnectorResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[RegisterConnectorError](src/AmazonAppflow/Errors/RegisterConnectorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;RegisterConnectorResponse, RegisterConnectorError&gt;&gt; RegisterConnectorAsResult(RegisterConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; ResetConnectorMetadataCache(ResetConnectorMetadataCacheOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Resets metadata about your connector entities that Amazon AppFlow stored in its cache. Use this action when you want Amazon AppFlow to return the latest information about the data that you have in a source application. Amazon AppFlow returns metadata about your entities when you use the ListConnectorEntities or DescribeConnectorEntities actions. Following these actions, Amazon AppFlow caches the metadata to reduce the number of API requests that it must send to the source application. Amazon AppFlow automatically resets the cache once every hour, but you can use this action when you want to get the latest metadata right away.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connectors.ResetConnectorMetadataCache(
        new ResetConnectorMetadataCacheOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<ResetConnectorMetadataCacheError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Connectors.ResetConnectorMetadataCacheAsResult(
    new ResetConnectorMetadataCacheOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ResetConnectorMetadataCacheOperationRequest](src/AmazonAppflow/Requests/Connectors/ResetConnectorMetadataCacheOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[ResetConnectorMetadataCacheError](src/AmazonAppflow/Errors/ResetConnectorMetadataCacheError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, ResetConnectorMetadataCacheError&gt;&gt; ResetConnectorMetadataCacheAsResult(ResetConnectorMetadataCacheOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UnregisterConnector(UnregisterConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Unregisters the custom connector registered in your account that matches the connector label provided in the request.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connectors.UnregisterConnector(new UnregisterConnectorOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UnregisterConnectorError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Connectors.UnregisterConnectorAsResult(new UnregisterConnectorOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UnregisterConnectorOperationRequest](src/AmazonAppflow/Requests/Connectors/UnregisterConnectorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[UnregisterConnectorError](src/AmazonAppflow/Errors/UnregisterConnectorError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UnregisterConnectorError&gt;&gt; UnregisterConnectorAsResult(UnregisterConnectorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateConnectorProfileResponse&gt; UpdateConnectorProfile(UpdateConnectorProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a given connector profile associated with your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connectors.UpdateConnectorProfile(new UpdateConnectorProfileOperationRequest());
    // TODO: Handle 'response' of type UpdateConnectorProfileResponse
}
catch (ApiException<UpdateConnectorProfileError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Connectors.UpdateConnectorProfileAsResult(new UpdateConnectorProfileOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateConnectorProfileResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConnectorProfileOperationRequest](src/AmazonAppflow/Requests/Connectors/UpdateConnectorProfileOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateConnectorProfileResponse](src/AmazonAppflow/Models/UpdateConnectorProfileResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[UpdateConnectorProfileError](src/AmazonAppflow/Errors/UpdateConnectorProfileError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateConnectorProfileResponse, UpdateConnectorProfileError&gt;&gt; UpdateConnectorProfileAsResult(UpdateConnectorProfileOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateConnectorRegistrationResponse&gt; UpdateConnectorRegistration(UpdateConnectorRegistrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates a custom connector that you've previously registered. This operation updates the connector with one of the following: The latest version of the AWS Lambda function that's assigned to the connector A new AWS Lambda function that you specify

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Connectors.UpdateConnectorRegistration(
        new UpdateConnectorRegistrationOperationRequest());
    // TODO: Handle 'response' of type UpdateConnectorRegistrationResponse
}
catch (ApiException<UpdateConnectorRegistrationError> ex)
{
    if (ex.Error.TryGetConnectorServerException(out var error))
    {
        // TODO: Handle 'error' of type ConnectorServerException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Connectors.UpdateConnectorRegistrationAsResult(
    new UpdateConnectorRegistrationOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateConnectorRegistrationResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConnectorServerException(out var payload))
    {
        // TODO: Handle 'payload' of type ConnectorServerException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateConnectorRegistrationOperationRequest](src/AmazonAppflow/Requests/Connectors/UpdateConnectorRegistrationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateConnectorRegistrationResponse](src/AmazonAppflow/Models/UpdateConnectorRegistrationResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[UpdateConnectorRegistrationError](src/AmazonAppflow/Errors/UpdateConnectorRegistrationError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateConnectorRegistrationResponse, UpdateConnectorRegistrationError&gt;&gt; UpdateConnectorRegistrationAsResult(UpdateConnectorRegistrationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Flows

> Source: [Flows](src/AmazonAppflow/Api/Flows.cs)

<details>
<summary><code>Task&lt;CancelFlowExecutionsResponse&gt; CancelFlowExecutions(CancelFlowExecutionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Cancels active runs for a flow. You can cancel all of the active runs for a flow, or you can cancel specific runs by providing their IDs. You can cancel a flow run only when the run is in progress. You can't cancel a run that has already completed or failed. You also can't cancel a run that's scheduled to occur but hasn't started yet. To prevent a scheduled run, you can deactivate the flow with the StopFlow action. You cannot resume a run after you cancel it. When you send your request, the status for each run becomes CancelStarted. When the cancellation completes, the status becomes Canceled. When you cancel a run, you still incur charges for any data that the run already processed before the cancellation. If the run had already written some data to the flow destination, then that data remains in the destination. If you configured the flow to use a batch API (such as the Salesforce Bulk API 2.0), then the run will finish reading or writing its entire batch of data after the cancellation. For these operations, the data processing charges for Amazon AppFlow apply. For the pricing information, see Amazon AppFlow pricing.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.CancelFlowExecutions(new CancelFlowExecutionsOperationRequest());
    // TODO: Handle 'response' of type CancelFlowExecutionsResponse
}
catch (ApiException<CancelFlowExecutionsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Flows.CancelFlowExecutionsAsResult(new CancelFlowExecutionsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CancelFlowExecutionsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CancelFlowExecutionsOperationRequest](src/AmazonAppflow/Requests/Flows/CancelFlowExecutionsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CancelFlowExecutionsResponse](src/AmazonAppflow/Models/CancelFlowExecutionsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[CancelFlowExecutionsError](src/AmazonAppflow/Errors/CancelFlowExecutionsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CancelFlowExecutionsResponse, CancelFlowExecutionsError&gt;&gt; CancelFlowExecutionsAsResult(CancelFlowExecutionsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;CreateFlowResponse&gt; CreateFlow(CreateFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables your application to create a new flow using Amazon AppFlow. You must create a connector profile before calling this API. Please note that the Request Syntax below shows syntax for multiple destinations, however, you can only transfer data to one item in this list at a time. Amazon AppFlow does not currently support flows to multiple destinations at once.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.CreateFlow(new CreateFlowOperationRequest());
    // TODO: Handle 'response' of type CreateFlowResponse
}
catch (ApiException<CreateFlowError> ex)
{
    if (ex.Error.TryGetConnectorServerException(out var error))
    {
        // TODO: Handle 'error' of type ConnectorServerException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Flows.CreateFlowAsResult(new CreateFlowOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type CreateFlowResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConnectorServerException(out var payload))
    {
        // TODO: Handle 'payload' of type ConnectorServerException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateFlowOperationRequest](src/AmazonAppflow/Requests/Flows/CreateFlowOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[CreateFlowResponse](src/AmazonAppflow/Models/CreateFlowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[CreateFlowError](src/AmazonAppflow/Errors/CreateFlowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;CreateFlowResponse, CreateFlowError&gt;&gt; CreateFlowAsResult(CreateFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; DeleteFlow(DeleteFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Enables your application to delete an existing flow. Before deleting the flow, Amazon AppFlow validates the request by checking the flow configuration and status. You can delete flows one at a time.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.DeleteFlow(new DeleteFlowOperationRequest());
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<DeleteFlowError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Flows.DeleteFlowAsResult(new DeleteFlowOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteFlowOperationRequest](src/AmazonAppflow/Requests/Flows/DeleteFlowOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[DeleteFlowError](src/AmazonAppflow/Errors/DeleteFlowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, DeleteFlowError&gt;&gt; DeleteFlowAsResult(DeleteFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeFlowResponse&gt; DescribeFlow(DescribeFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides a description of the specified flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.DescribeFlow(new DescribeFlowOperationRequest());
    // TODO: Handle 'response' of type DescribeFlowResponse
}
catch (ApiException<DescribeFlowError> ex)
{
    if (ex.Error.TryGetResourceNotFoundException(out var error))
    {
        // TODO: Handle 'error' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Flows.DescribeFlowAsResult(new DescribeFlowOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeFlowResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetResourceNotFoundException(out var payload))
    {
        // TODO: Handle 'payload' of type ResourceNotFoundException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFlowOperationRequest](src/AmazonAppflow/Requests/Flows/DescribeFlowOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeFlowResponse](src/AmazonAppflow/Models/DescribeFlowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[DescribeFlowError](src/AmazonAppflow/Errors/DescribeFlowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeFlowResponse, DescribeFlowError&gt;&gt; DescribeFlowAsResult(DescribeFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;DescribeFlowExecutionRecordsResponse&gt; DescribeFlowExecutionRecords(DescribeFlowExecutionRecordsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Fetches the execution history of the flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.DescribeFlowExecutionRecords(new DescribeFlowExecutionRecordsOperationRequest());
    // TODO: Handle 'response' of type DescribeFlowExecutionRecordsResponse
}
catch (ApiException<DescribeFlowExecutionRecordsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Flows.DescribeFlowExecutionRecordsAsResult(
    new DescribeFlowExecutionRecordsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type DescribeFlowExecutionRecordsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeFlowExecutionRecordsOperationRequest](src/AmazonAppflow/Requests/Flows/DescribeFlowExecutionRecordsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[DescribeFlowExecutionRecordsResponse](src/AmazonAppflow/Models/DescribeFlowExecutionRecordsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[DescribeFlowExecutionRecordsError](src/AmazonAppflow/Errors/DescribeFlowExecutionRecordsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;DescribeFlowExecutionRecordsResponse, DescribeFlowExecutionRecordsError&gt;&gt; DescribeFlowExecutionRecordsAsResult(DescribeFlowExecutionRecordsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;ListFlowsResponse&gt; ListFlows(ListFlowsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists all of the flows associated with your account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.ListFlows(new ListFlowsOperationRequest());
    // TODO: Handle 'response' of type ListFlowsResponse
}
catch (ApiException<ListFlowsError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Flows.ListFlowsAsResult(new ListFlowsOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListFlowsResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListFlowsOperationRequest](src/AmazonAppflow/Requests/Flows/ListFlowsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListFlowsResponse](src/AmazonAppflow/Models/ListFlowsResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[ListFlowsError](src/AmazonAppflow/Errors/ListFlowsError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListFlowsResponse, ListFlowsError&gt;&gt; ListFlowsAsResult(ListFlowsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StartFlowResponse&gt; StartFlow(StartFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Activates an existing flow. For on-demand flows, this operation runs the flow immediately. For schedule and event-triggered flows, this operation activates the flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.StartFlow(new StartFlowOperationRequest());
    // TODO: Handle 'response' of type StartFlowResponse
}
catch (ApiException<StartFlowError> ex)
{
    if (ex.Error.TryGetServiceQuotaExceededException(out var error))
    {
        // TODO: Handle 'error' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Flows.StartFlowAsResult(new StartFlowOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StartFlowResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetServiceQuotaExceededException(out var payload))
    {
        // TODO: Handle 'payload' of type ServiceQuotaExceededException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StartFlowOperationRequest](src/AmazonAppflow/Requests/Flows/StartFlowOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StartFlowResponse](src/AmazonAppflow/Models/StartFlowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[StartFlowError](src/AmazonAppflow/Errors/StartFlowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StartFlowResponse, StartFlowError&gt;&gt; StartFlowAsResult(StartFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;StopFlowResponse&gt; StopFlow(StopFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Deactivates the existing flow. For on-demand flows, this operation returns an unsupportedOperationException error message. For schedule and event-triggered flows, this operation deactivates the flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.StopFlow(new StopFlowOperationRequest());
    // TODO: Handle 'response' of type StopFlowResponse
}
catch (ApiException<StopFlowError> ex)
{
    if (ex.Error.TryGetUnsupportedOperationException(out var error))
    {
        // TODO: Handle 'error' of type UnsupportedOperationException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Flows.StopFlowAsResult(new StopFlowOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type StopFlowResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetUnsupportedOperationException(out var payload))
    {
        // TODO: Handle 'payload' of type UnsupportedOperationException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[StopFlowOperationRequest](src/AmazonAppflow/Requests/Flows/StopFlowOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[StopFlowResponse](src/AmazonAppflow/Models/StopFlowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[StopFlowError](src/AmazonAppflow/Errors/StopFlowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;StopFlowResponse, StopFlowError&gt;&gt; StopFlowAsResult(StopFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;UpdateFlowResponse&gt; UpdateFlow(UpdateFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Updates an existing flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Flows.UpdateFlow(new UpdateFlowOperationRequest());
    // TODO: Handle 'response' of type UpdateFlowResponse
}
catch (ApiException<UpdateFlowError> ex)
{
    if (ex.Error.TryGetConnectorServerException(out var error))
    {
        // TODO: Handle 'error' of type ConnectorServerException
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Flows.UpdateFlowAsResult(new UpdateFlowOperationRequest());
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type UpdateFlowResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetConnectorServerException(out var payload))
    {
        // TODO: Handle 'payload' of type ConnectorServerException
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateFlowOperationRequest](src/AmazonAppflow/Requests/Flows/UpdateFlowOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[UpdateFlowResponse](src/AmazonAppflow/Models/UpdateFlowResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[UpdateFlowError](src/AmazonAppflow/Errors/UpdateFlowError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;UpdateFlowResponse, UpdateFlowError&gt;&gt; UpdateFlowAsResult(UpdateFlowOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Tags

> Source: [Tags](src/AmazonAppflow/Api/Tags.cs)

<details>
<summary><code>Task&lt;ListTagsForResourceResponse&gt; ListTagsForResource(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Retrieves the tags that are associated with a specified flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.ListTagsForResource(new ListTagsForResourceRequest
    {
        ResourceArn = "some example string",
    });
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.ListTagsForResourceAsResult(new ListTagsForResourceRequest
{
    ResourceArn = "some example string",
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type ListTagsForResourceResponse
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceRequest](src/AmazonAppflow/Requests/Tags/ListTagsForResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>[ListTagsForResourceResponse](src/AmazonAppflow/Models/ListTagsForResourceResponse.cs)</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonAppflow/Errors/ListTagsForResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;ListTagsForResourceResponse, ListTagsForResourceError&gt;&gt; ListTagsForResourceAsResult(ListTagsForResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; TagResource(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Applies a tag to the specified flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.TagResource(new TagResourceRequest { ResourceArn = "some example string" });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.TagResourceAsResult(new TagResourceRequest { ResourceArn = "some example string" });
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceRequest](src/AmazonAppflow/Requests/Tags/TagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonAppflow/Errors/TagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, TagResourceError&gt;&gt; TagResourceAsResult(TagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;&gt; UntagResource(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Removes a tag from the specified flow.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    var response = await client.Tags.UntagResource(new UntagResourceRequest
    {
        ResourceArn = "some example string",
        TagKeys = ["some example string"],
    });
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetValidationExceptionModel(out var error))
    {
        // TODO: Handle 'error' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Usage as result

<dl>
<dd>

```csharp
var result = await client.Tags.UntagResourceAsResult(new UntagResourceRequest
{
    ResourceArn = "some example string",
    TagKeys = ["some example string"],
});
// TODO: Use 'result.StatusCode' and 'result.Headers' to read the raw response status and headers
if (result.TryGetResponse(out var response))
{
    // TODO: Handle 'response' of type IReadOnlyDictionary<string, JsonElement>
}
else if (result.TryGetError(out var error))
{
    if (error.TryGetValidationExceptionModel(out var payload))
    {
        // TODO: Handle 'payload' of type ValidationExceptionModel
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceRequest](src/AmazonAppflow/Requests/Tags/UntagResourceRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: <code>IReadOnlyDictionary&lt;string, JsonElement&gt;</code>

**OnError**: <code>[ApiException](src/AmazonAppflow/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonAppflow/Errors/UntagResourceError.cs)&gt;</code>

**AsResult**: <code>Task&lt;ApiResult&lt;IReadOnlyDictionary&lt;string, JsonElement&gt;, UntagResourceError&gt;&gt; UntagResourceAsResult(UntagResourceRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code>

</dd>
</dl>

</dd>
</dl>

</details>

