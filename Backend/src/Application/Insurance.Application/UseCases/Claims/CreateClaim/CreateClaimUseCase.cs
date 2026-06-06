using FluentValidation;
using Insurance.Application.Exceptions;
using Insurance.Application.Interfaces;
using Insurance.Domain.Entities;
using Insurance.Domain.Enums;

namespace Insurance.Application.UseCases.Claims.CreateClaim;

// Caso de uso: registrar siniestro sobre póliza activa del usuario autenticado.
public sealed class CreateClaimUseCase(
    IPolicyRepository policyRepository,
    IClaimRepository claimRepository,
    IValidator<CreateClaimInput> validator)
{
    public async Task<CreateClaimOutput> ExecuteAsync(CreateClaimInput input, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(input, cancellationToken);

        var policy = await policyRepository.GetByIdAsync(input.PolicyId, cancellationToken);
        if (policy is null)
            throw new NotFoundException("Policy not found.");

        if (policy.UserId != input.UserId)
            throw new UnauthorizedAppException("You do not own this policy.");

        if (policy.Status != PolicyStatus.Active)
            throw new ConflictException("Cannot create a claim on a non-active policy.");

        var claim = new Claim
        {
            Id = Guid.NewGuid(),
            PolicyId = policy.Id,
            UserId = input.UserId,
            Description = input.Description,
            ReportedAmount = input.ReportedAmount,
            Status = ClaimStatus.Created,
            CreatedAt = DateTimeOffset.UtcNow
        };

        await claimRepository.AddAsync(claim, cancellationToken);

        return new CreateClaimOutput { ClaimId = claim.Id };
    }
}
