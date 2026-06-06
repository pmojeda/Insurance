namespace Insurance.Web.Infrastructure.Session;

/// <summary>
/// Persiste accessToken y expiresAt en ASP.NET Session tras el login.
/// Patrón Repository sobre ISession; inyectado como scoped por petición HTTP.
/// </summary>
public sealed class SessionAuthTokenStore(IHttpContextAccessor httpContextAccessor) : ISessionAuthTokenStore
{
  private const string AccessTokenKey = "Insurance.AccessToken";
  private const string ExpiresAtKey = "Insurance.ExpiresAt";

  public void SaveToken(string accessToken, DateTimeOffset expiresAt)
  {
    var session = GetSessionOrThrow();
    session.SetString(AccessTokenKey, accessToken);
    session.SetString(ExpiresAtKey, expiresAt.ToString("O"));
  }

  public string? GetAccessToken() => GetSession()?.GetString(AccessTokenKey);

  public DateTimeOffset? GetExpiresAt()
  {
    var expiresAtRaw = GetSession()?.GetString(ExpiresAtKey);
    return DateTimeOffset.TryParse(expiresAtRaw, out var expiresAt) ? expiresAt : null;
  }

  /// <summary>
  /// Comprueba si hay token y si la fecha de expiración del JWT aún no pasó (con margen de 1 minuto).
  /// </summary>
  public bool HasValidToken()
  {
    var accessToken = GetAccessToken();
    var expiresAt = GetExpiresAt();
    if (string.IsNullOrWhiteSpace(accessToken) || expiresAt is null)
    {
      return false;
    }

    return expiresAt.Value > DateTimeOffset.UtcNow.AddMinutes(1);
  }

  public void Clear()
  {
    var session = GetSession();
    session?.Remove(AccessTokenKey);
    session?.Remove(ExpiresAtKey);
  }

  private ISession? GetSession() => httpContextAccessor.HttpContext?.Session;

  private ISession GetSessionOrThrow() =>
    httpContextAccessor.HttpContext?.Session
    ?? throw new InvalidOperationException("No hay HttpContext.Session disponible.");
}
