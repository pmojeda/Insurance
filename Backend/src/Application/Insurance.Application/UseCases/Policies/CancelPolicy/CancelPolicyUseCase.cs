using FluentValidation;
using Insurance.Application.Exceptions;
using Insurance.Application.Interfaces;
using Insurance.Domain.Enums;

namespace Insurance.Application.UseCases.Policies.CancelPolicy;

// Caso de uso: cancelar una póliza. Verifica que el UserId del JWT sea el dueño (ownership) antes de cambiar el estado.
public sealed class CancelPolicyUseCase(
    IPolicyRepository policyRepository,
    IValidator<CancelPolicyInput> validator)
{
    public async Task<CancelPolicyOutput> ExecuteAsync(CancelPolicyInput input, CancellationToken cancellationToken)
    {
        await validator.ValidateAndThrowAsync(input, cancellationToken);

        var policy = await policyRepository.GetByIdAsync(input.PolicyId, cancellationToken);
        if (policy is null)
            throw new NotFoundException("Policy not found.");

        if (policy.UserId != input.UserId)
            throw new UnauthorizedAppException("You do not own this policy.");

        if (policy.Status == PolicyStatus.Cancelled)
            throw new ConflictException("Policy is already cancelled.");

        policy.Status = PolicyStatus.Cancelled;
        await policyRepository.UpdateAsync(policy, cancellationToken);

        return new CancelPolicyOutput { PolicyId = policy.Id };
    }
}
