using Insurance.Web.Infrastructure.Auth;
using Insurance.Web.Models.ViewModels;
using Insurance.Web.Services.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Insurance.Web.Controllers;

/// <summary>
/// Listado y cancelación de pólizas del usuario autenticado (GET /api/policies, POST .../cancel).
/// Requiere cookie MVC y JWT válido en sesión (filtro ValidSessionTokenFilter).
/// </summary>
[Authorize(AuthenticationSchemes = AuthConstants.CookieScheme)]
[ServiceFilter(typeof(ValidSessionTokenFilter))]
public sealed class PoliciesController(IInsuranceApiClient apiClient, ILogger<PoliciesController> logger) : Controller
{
  [HttpGet]
  public async Task<IActionResult> Index(CancellationToken cancellationToken)
  {
    try
    {
      var output = await apiClient.GetUserPoliciesAsync(cancellationToken);
      var viewModel = new PoliciesIndexViewModel
      {
        Policies = output.Policies ?? []
      };
      return View(viewModel);
    }
    catch (InsuranceApiException apiException)
    {
      logger.LogWarning(apiException, "Error al listar pólizas (traceId: {TraceId})", apiException.TraceId);
      TempData["Error"] = apiException.GetUserMessage();
      return View(new PoliciesIndexViewModel());
    }
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Cancel(Guid policyId, CancellationToken cancellationToken)
  {
    try
    {
      await apiClient.CancelPolicyAsync(policyId, cancellationToken);
      TempData["Success"] = "La póliza se canceló correctamente.";
    }
    catch (InsuranceApiException apiException)
    {
      logger.LogWarning(apiException, "Error al cancelar póliza (traceId: {TraceId})", apiException.TraceId);
      TempData["Error"] = apiException.GetUserMessage();
    }

    return RedirectToAction(nameof(Index));
  }
}
