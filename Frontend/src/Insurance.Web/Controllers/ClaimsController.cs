using Insurance.Web.Infrastructure.Auth;
using Insurance.Web.Models.ViewModels;
using Insurance.Web.Services.Api;
using Insurance.Web.Services.Api.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Insurance.Web.Controllers;

/// <summary>
/// Alta de siniestros vía POST /api/claims. Carga pólizas del usuario para el desplegable del formulario.
/// </summary>
[Authorize(AuthenticationSchemes = AuthConstants.CookieScheme)]
[ServiceFilter(typeof(ValidSessionTokenFilter))]
public sealed class ClaimsController(IInsuranceApiClient apiClient, ILogger<ClaimsController> logger) : Controller
{
  [HttpGet]
  public async Task<IActionResult> Create(CancellationToken cancellationToken)
  {
    var viewModel = await BuildViewModelAsync(null, cancellationToken);
    return View(viewModel);
  }

  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Create(CreateClaimViewModel model, CancellationToken cancellationToken)
  {
    if (!ModelState.IsValid)
    {
      model.PolicyOptions = await LoadPolicyOptionsAsync(cancellationToken);
      return View(model);
    }

    try
    {
      var response = await apiClient.CreateClaimAsync(
        new CreateClaimRequest
        {
          PolicyId = model.PolicyId,
          Description = model.Description,
          ReportedAmount = model.ReportedAmount
        },
        cancellationToken);

      model.CreatedClaimId = response.ClaimId;
      model.PolicyOptions = await LoadPolicyOptionsAsync(cancellationToken);
      TempData["Success"] = $"Siniestro registrado. Id: {response.ClaimId}";
      return View(model);
    }
    catch (InsuranceApiException apiException)
    {
      logger.LogWarning(apiException, "Error al crear siniestro (traceId: {TraceId})", apiException.TraceId);
      ModelState.AddModelError(string.Empty, apiException.GetUserMessage());
      model.PolicyOptions = await LoadPolicyOptionsAsync(cancellationToken);
      return View(model);
    }
  }

  private async Task<CreateClaimViewModel> BuildViewModelAsync(CreateClaimViewModel? model, CancellationToken cancellationToken)
  {
    var policyOptions = await LoadPolicyOptionsAsync(cancellationToken);
    if (model is null)
    {
      return new CreateClaimViewModel { PolicyOptions = policyOptions };
    }

    model.PolicyOptions = policyOptions;
    return model;
  }

  /// <summary>
  /// Obtiene pólizas activas de la API para poblar el &lt;select&gt; del formulario.
  /// </summary>
  private async Task<IEnumerable<SelectListItem>> LoadPolicyOptionsAsync(CancellationToken cancellationToken)
  {
    try
    {
      var output = await apiClient.GetUserPoliciesAsync(cancellationToken);
      return (output.Policies ?? [])
        .Where(policy => policy.Status == PolicyStatus.Active)
        .Select(policy => new SelectListItem
        {
          Value = policy.Id.ToString(),
          Text = $"{policy.Id:N} — {policy.Province} — ${policy.InsuredValue:N0}"
        })
        .ToList();
    }
    catch (InsuranceApiException)
    {
      return [];
    }
  }
}
