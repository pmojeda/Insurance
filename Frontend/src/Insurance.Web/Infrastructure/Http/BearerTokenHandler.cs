using System.Net.Http.Headers;
using Insurance.Web.Infrastructure.Session;

namespace Insurance.Web.Infrastructure.Http;

/// <summary>
/// Handler de la cadena HttpClient (patrón DelegatingHandler) que agrega el header Authorization: Bearer
/// cuando hay un JWT válido en la sesión del servidor. El token nunca se expone al navegador.
/// </summary>
public sealed class BearerTokenHandler(ISessionAuthTokenStore tokenStore) : DelegatingHandler
{
  protected override async Task<HttpResponseMessage> SendAsync(
    HttpRequestMessage request,
    CancellationToken cancellationToken)
  {
    var accessToken = tokenStore.GetAccessToken();
    if (!string.IsNullOrWhiteSpace(accessToken))
    {
      request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
    }

    return await base.SendAsync(request, cancellationToken);
  }
}
