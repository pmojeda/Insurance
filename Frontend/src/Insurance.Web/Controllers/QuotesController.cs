using Insurance.Web.Models.ViewModels;
using Insurance.Web.Services.Api;
using Insurance.Web.Services.Api.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Insurance.Web.Controllers;

/// <summary>
/// Cotización pública: formulario MVC que delega en POST /api/quotes sin lógica de precios local.
/// </summary>
[AllowAnonymous]
public sealed class QuotesController(IInsuranceApiClient apiClient, ILogger<QuotesController> logger) : Controller
{
  [HttpGet]
  public IActionResult Create() => View(new CreateQuoteViewModel());

  [HttpPost]
  [ValidateAntiForgeryToken]
  public async Task<IActionResult> Create(CreateQuoteViewModel model, CancellationToken cancellationToken)
  {
    if (!ModelState.IsValid)
    {
      return View(model);
    }

    try
    {
      var response = await apiClient.CreateQuoteAsync(
        new CreateQuoteRequest
        {
          InsuredValue = model.InsuredValue,
          Province = model.Province,
          PropertyType = model.PropertyType,
          CoverageLevel = model.CoverageLevel
        },
        cancellationToken);

      model.Result = new CreateQuoteResultViewModel
      {
        QuoteId = response.QuoteId,
        Premium = response.Premium,
        RulesVersion = response.RulesVersion
      };

      return View(model);
    }
    catch (InsuranceApiException apiException)
    {
      logger.LogWarning(apiException, "Error al cotizar (traceId: {TraceId})", apiException.TraceId);
      ModelState.AddModelError(string.Empty, apiException.GetUserMessage());
      return View(model);
    }
  }
}
