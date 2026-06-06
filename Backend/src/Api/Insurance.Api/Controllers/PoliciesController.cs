using Insurance.Api.Extensions;
using Insurance.Application.UseCases.Policies.CancelPolicy;
using Insurance.Application.UseCases.Policies.GetUserPolicies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Insurance.Api.Controllers;

// Pólizas del usuario autenticado: requiere JWT; el userId sale de claims, no del body.
[ApiController]
[Authorize]
[Route("api/policies")]
public sealed class PoliciesController(
    GetUserPoliciesUseCase getUserPoliciesUseCase,
    CancelPolicyUseCase cancelPolicyUseCase) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(GetUserPoliciesOutput), StatusCodes.Status200OK)]
    public async Task<ActionResult<GetUserPoliciesOutput>> GetMine(CancellationToken cancellationToken)
    {
        var userId = User.GetUserIdOrThrow();
        var output = await getUserPoliciesUseCase.ExecuteAsync(new GetUserPoliciesInput { UserId = userId }, cancellationToken);
        return Ok(output);
    }

    [HttpPost("{policyId:guid}/cancel")]
    [ProducesResponseType(typeof(CancelPolicyOutput), StatusCodes.Status200OK)]
    public async Task<ActionResult<CancelPolicyOutput>> Cancel(Guid policyId, CancellationToken cancellationToken)
    {
        var userId = User.GetUserIdOrThrow();
        var output = await cancelPolicyUseCase.ExecuteAsync(new CancelPolicyInput
        {
            UserId = userId,
            PolicyId = policyId
        }, cancellationToken);

        return Ok(output);
    }
}
