using Insurance.Api.Extensions;
using Insurance.Application.UseCases.Claims.CreateClaim;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Insurance.Api.Controllers;

// Alta de siniestros: endpoint protegido; combina userId del token con datos del body.
[ApiController]
[Authorize]
[Route("api/claims")]
public sealed class ClaimsController(CreateClaimUseCase createClaimUseCase) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(CreateClaimResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CreateClaimResponse>> Create([FromBody] CreateClaimRequest request, CancellationToken cancellationToken)
    {
        var userId = User.GetUserIdOrThrow();
        var output = await createClaimUseCase.ExecuteAsync(new CreateClaimInput
        {
            UserId = userId,
            PolicyId = request.PolicyId,
            Description = request.Description,
            ReportedAmount = request.ReportedAmount
        }, cancellationToken);

        return Ok(new CreateClaimResponse(output.ClaimId));
    }
}

// Contrato JSON para crear un siniestro.
public sealed record CreateClaimRequest(Guid PolicyId, string Description, decimal ReportedAmount);
public sealed record CreateClaimResponse(Guid ClaimId);
