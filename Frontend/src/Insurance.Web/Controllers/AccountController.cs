using System.Security.Claims;
using Insurance.Web.Infrastructure.Auth;
using Insurance.Web.Infrastructure.Session;
using Insurance.Web.Models.ViewModels;
using Insurance.Web.Services.Api;
using Insurance.Web.Services.Api.Contracts;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Insurance.Web.Controllers;

/// <summary>
/// Controlador MVC de autenticación en la UI: login y logout.
/// Llama a POST /api/auth/login y guarda el JWT en sesión de servidor; la cookie MVC solo marca sesión de UI.
/// </summary>
public sealed class AccountController(
  IInsuranceApiClient apiClient,
  ISessionAuthTokenStore tokenStore,
  ILogger<AccountController> logger) : Controller
{
  [HttpGet]
  [AllowAnonymous]
  public IActionResult Login(bool? expired)
  {
    if (User.Identity?.IsAuthenticated == true)
    {
      return RedirectToAction("Index", "Policies");
    }

    if (expired == true)
    {
      ViewData["Message"] = "Tu sesión expiró. Volvé a iniciar sesión.";
    }

    return View(new LoginViewModel());
  }

  [HttpPost]
  [AllowAnonymous]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Login(LoginViewModel model, CancellationToken cancellationToken)
  {
    if (!ModelState.IsValid)
    {
      return View(model);
    }

    try
    {
      var loginResponse = await apiClient.LoginAsync(
        new LoginRequest { Email = model.Email, Password = model.Password },
        cancellationToken);

      if (string.IsNullOrWhiteSpace(loginResponse.AccessToken))
      {
        ModelState.AddModelError(string.Empty, "La API no devolvió un token de acceso.");
        return View(model);
      }

      tokenStore.SaveToken(loginResponse.AccessToken, loginResponse.ExpiresAt);

      var claims = new List<Claim>
      {
        new(ClaimTypes.Email, model.Email),
        new(AuthConstants.EmailClaimType, model.Email)
      };

      var identity = new ClaimsIdentity(claims, AuthConstants.CookieScheme);
      var principal = new ClaimsPrincipal(identity);
      await HttpContext.SignInAsync(AuthConstants.CookieScheme, principal);

      return RedirectToAction("Index", "Policies");
    }
    catch (InsuranceApiException apiException)
    {
      logger.LogWarning(apiException, "Error de login en la API (traceId: {TraceId})", apiException.TraceId);
      ModelState.AddModelError(string.Empty, apiException.GetUserMessage());
      return View(model);
    }
  }

  [HttpPost]
  [Authorize]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Logout()
  {
    tokenStore.Clear();
    await HttpContext.SignOutAsync(AuthConstants.CookieScheme);
    return RedirectToAction("Index", "Home");
  }
}
