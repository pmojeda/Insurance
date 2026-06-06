using FluentValidation;
using Insurance.Application.Interfaces;

namespace Insurance.Application.UseCases.Policies.GetUserPolicies;

// Caso de uso: listar pólizas del usuario autenticado, proyectadas a DTOs de salida.
public sealed class GetUserPoliciesUseCase(
    IPolicyRepository policyRepository,
    IValidator<GetUserPoliciesInput> validator)
{
    public async Task<GetUserPoliciesOutput> ExecuteAsync(GetUserPoliciesInput input, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(input, cancellationToken);

        var policies = await policyRepository.GetByUserIdAsync(input.UserId, cancellationToken);
        var policySummaries = policies.Select(p => new PolicySummaryDto
        {
            Id = p.Id,
            Status = p.Status,
            CoverageLevel = p.CoverageLevel,
            Province = p.InsuredProperty.Address.Province,
            InsuredValue = p.InsuredProperty.InsuredValue,
            CreatedAt = p.CreatedAt
        }).ToList();

        return new GetUserPoliciesOutput { Policies = policySummaries };
    }
}
