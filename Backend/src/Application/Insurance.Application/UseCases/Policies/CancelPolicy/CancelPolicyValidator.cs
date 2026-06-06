using FluentValidation;

namespace Insurance.Application.UseCases.Policies.CancelPolicy;

// Reglas FluentValidation para CancelPolicyInput.
public sealed class CancelPolicyValidator : AbstractValidator<CancelPolicyInput>
{
    public CancelPolicyValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.PolicyId).NotEmpty();
    }
}
