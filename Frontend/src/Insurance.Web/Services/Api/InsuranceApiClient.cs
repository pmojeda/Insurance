using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Insurance.Web.Services.Api.Contracts;

namespace Insurance.Web.Services.Api;

/// <summary>
/// Implementación manual del cliente HTTP según openapi/swagger.json.
/// Patrón Gateway: centraliza rutas, serialización JSON (camelCase + enums como string) y traducción de errores.
/// Se registra con IHttpClientFactory y BearerTokenHandler en la cadena de handlers.
/// </summary>
public sealed class InsuranceApiClient(HttpClient httpClient) : IInsuranceApiClient
{
  private static readonly JsonSerializerOptions JsonOptions = new()
  {
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = true,
    Converters = { new JsonStringEnumConverter() }
  };

  public Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken) =>
    SendAsync<LoginResponse>(HttpMethod.Post, "api/auth/login", request, cancellationToken);

  public Task<CreateQuoteResponse> CreateQuoteAsync(CreateQuoteRequest request, CancellationToken cancellationToken) =>
    SendAsync<CreateQuoteResponse>(HttpMethod.Post, "api/quotes", request, cancellationToken);

  public Task<GetUserPoliciesOutput> GetUserPoliciesAsync(CancellationToken cancellationToken) =>
    SendAsync<GetUserPoliciesOutput>(HttpMethod.Get, "api/policies", requestBody: null, cancellationToken);

  public Task<CancelPolicyOutput> CancelPolicyAsync(Guid policyId, CancellationToken cancellationToken) =>
    SendAsync<CancelPolicyOutput>(HttpMethod.Post, $"api/policies/{policyId}/cancel", requestBody: null, cancellationToken);

  public Task<CreateClaimResponse> CreateClaimAsync(CreateClaimRequest request, CancellationToken cancellationToken) =>
    SendAsync<CreateClaimResponse>(HttpMethod.Post, "api/claims", request, cancellationToken);

  /// <summary>
  /// Envía la petición HTTP, deserializa la respuesta exitosa o lanza <see cref="InsuranceApiException"/>.
  /// </summary>
  private async Task<TResponse> SendAsync<TResponse>(
    HttpMethod method,
    string relativePath,
    object? requestBody,
    CancellationToken cancellationToken)
  {
    using var request = new HttpRequestMessage(method, relativePath);
    if (requestBody is not null)
    {
      request.Content = JsonContent.Create(requestBody, options: JsonOptions);
    }

    using var response = await httpClient.SendAsync(request, cancellationToken);

    if (response.IsSuccessStatusCode)
    {
      var successBody = await response.Content.ReadFromJsonAsync<TResponse>(JsonOptions, cancellationToken);
      if (successBody is null)
      {
        throw new InsuranceApiException(
          (int)response.StatusCode,
          "Respuesta vacía",
          "La API devolvió 200 sin cuerpo JSON.",
          traceId: null);
      }

      return successBody;
    }

    throw await BuildExceptionFromErrorResponseAsync(response, cancellationToken);
  }

  /// <summary>
  /// Lee el cuerpo JSON de error del backend y construye una excepción tipada con mensaje para la UI.
  /// </summary>
  private static async Task<InsuranceApiException> BuildExceptionFromErrorResponseAsync(
    HttpResponseMessage response,
    CancellationToken cancellationToken)
  {
    var statusCode = (int)response.StatusCode;
    ApiErrorBody? errorBody = null;

    try
    {
      await using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
      errorBody = await JsonSerializer.DeserializeAsync<ApiErrorBody>(stream, JsonOptions, cancellationToken);
    }
    catch (JsonException)
    {
      // El cuerpo no es JSON; se usa mensaje genérico.
    }

    var title = errorBody?.Title ?? response.ReasonPhrase ?? "Error en la API";
    var validationErrors = errorBody?.Errors?
      .Where(error => error.Message is not null)
      .Select(error => (error.Field ?? string.Empty, error.Message!))
      .ToList();

    return new InsuranceApiException(
      statusCode,
      title,
      errorBody?.Detail,
      errorBody?.TraceId,
      validationErrors);
  }
}
