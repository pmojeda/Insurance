namespace Insurance.Web.Infrastructure.Session;

/// <summary>
/// Abstracción (repositorio de sesión) para guardar y leer el JWT devuelto por POST /api/auth/login.
/// El JWT vive solo en el servidor (ISession), no en cookies accesibles por JavaScript.
/// </summary>
public interface ISessionAuthTokenStore
{
  void SaveToken(string accessToken, DateTimeOffset expiresAt);
  string? GetAccessToken();
  DateTimeOffset? GetExpiresAt();
  bool HasValidToken();
  void Clear();
}
