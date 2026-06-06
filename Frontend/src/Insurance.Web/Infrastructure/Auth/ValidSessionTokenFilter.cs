using Insurance.Web.Infrastructure.Session;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Insurance.Web.Infrastructure.Auth;

/// <summary>
/// Filtro MVC que verifica que el JWT en sesión siga vigente antes de acciones protegidas.
/// Si la cookie MVC existe pero el token expiró, cierra sesión y redirige al login.
/// </summary>
public sealed class ValidSessionTokenFilter(
  ISessionAuthTokenStore tokenStore,
  ILogger<ValidSessionTokenFilter> logger) : IAsyncActionFilter
{
  public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
  {
    if (context.HttpContext.User.Identity?.IsAuthenticated == true && !tokenStore.HasValidToken())
    {
      logger.LogInformation("Token de API expirado o ausente; cerrando sesión MVC.");
      tokenStore.Clear();
      await context.HttpContext.SignOutAsync(AuthConstants.CookieScheme);
      context.Result = new RedirectToActionResult("Login", "Account", new { expired = true });
      return;
    }

    await next();
  }
}
