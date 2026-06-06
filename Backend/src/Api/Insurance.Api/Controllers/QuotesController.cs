using Insurance.Application.UseCases.Quotes.CreateQuote;
using Insurance.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Insurance.Api.Controllers;

// Cotizaciones públicas (sin [Authorize]): mapea el body HTTP a CreateQuoteInput y ejecuta el caso de uso.
[ApiController]
[Route("api/quotes")]
public sealed class QuotesController(CreateQuoteUseCase createQuoteUseCase) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(CreateQuoteResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CreateQuoteResponse>> Create([FromBody] CreateQuoteRequest request, CancellationToken cancellationToken)
    {
        var output = await createQuoteUseCase.ExecuteAsync(new CreateQuoteInput
        {
            InsuredValue = request.InsuredValue,
            Province = request.Province,
            PropertyType = request.PropertyType,
            CoverageLevel = request.CoverageLevel
        }, cancellationToken);

        return Ok(new CreateQuoteResponse(output.QuoteId, output.Premium, output.RulesVersion));
    }
}

// Contrato JSON de cotización (enums como string en JSON).
public sealed record CreateQuoteRequest(
    decimal InsuredValue,
    string Province,
    PropertyType PropertyType,
    CoverageLevel CoverageLevel);

public sealed record CreateQuoteResponse(Guid QuoteId, decimal Premium, int RulesVersion);
