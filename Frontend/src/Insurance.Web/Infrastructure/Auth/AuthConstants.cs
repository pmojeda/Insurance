namespace Insurance.Web.Infrastructure.Auth;

/// <summary>
/// Constantes del esquema de autenticación por cookies de MVC (independiente del JWT de la API).
/// La cookie solo indica "usuario logueado en la UI"; el JWT para la API va en sesión de servidor.
/// </summary>
public static class AuthConstants
{
  public const string CookieScheme = "Insurance.Cookie";
  public const string EmailClaimType = "email";
}
